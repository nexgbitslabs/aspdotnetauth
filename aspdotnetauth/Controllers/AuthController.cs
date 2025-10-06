using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using aspdotnetauth.Entities;
using aspdotnetauth.Models;
using aspdotnetauth.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using OtpNet;
using QRCoder; 

namespace aspdotnetauth.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController(IAuthService authService) : ControllerBase
    {
        public static User user = new();

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterUserDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var user = await authService.RegisterAsync(dto);

            if (user == null)
                return Conflict(new { message = "Username already exists" });

            return Ok(new
            {
                message = "User registered successfully",
                user = new
                {
                    user.Id,
                    user.Username,
                    user.Role
                }
            });
        }

        [HttpPost("login")]
        public async Task<ActionResult<TokenResponseDto?>> Login([FromBody] LoginDto request)
        {
            if (string.IsNullOrEmpty(request.Username) || string.IsNullOrEmpty(request.Password))
                return BadRequest("Username and password are required");

            var result = await authService.LoginAsync(new UserDto
            {
                Username = request.Username,
                Password = request.Password
            });

            if (result is null)
                return Unauthorized("Invalid username or password");

            // If MFA is required, return a message, no tokens yet
            //if (result.IsMfaRequired)  // <-- a bool property in TokenResponseDto or custom DTO
            //{
            //    return Ok(new { message = "MFA_REQUIRED", username = request.Username });
            //}
            
            
            if (user.PreferredMfaMethod == "Authenticator" && !user.IsMfaEnabled && user.IsMfaRequired)
            {
                return Ok(new { message = "MFA_REQUIRED", username = request.Username });
            }
            else if (user.PreferredMfaMethod == "Authenticator" && user.IsMfaEnabled && user.IsMfaRequired)
            {
                return Ok(new { message = "OTP_REQUIRED", username = request.Username });
            }
            else if (user.PreferredMfaMethod == "Email")
            {
                return Ok(new { message = "EMAIL_OTP_REQUIRED", username = request.Username });
            }
           

            return Ok(result); // Tokens are included
        }
        //public async Task<ActionResult<TokenResponseDto?>> Login(UserDto request)
        //{
        //  var result = await authService.LoginAsync(request);
        //    if(result is null)
        //    {
        //        return BadRequest("Invalid username or password");
        //    }

        //    return Ok(result);
        //}
        [HttpGet("mfa-setup/{username}")]
        public async Task<ActionResult<MfaSetupResponseDto>> GetMfaSetup(string username)
        {
            if (string.IsNullOrEmpty(username))
                return BadRequest("Username is required.");

            // Fetch user from DB
            var user = await authService.GetUserByUsernameAsync(username);
            if (user == null)
                return NotFound("User not found.");

            // If the MFA secret is missing, generate one
            if (string.IsNullOrEmpty(user.MfaSecret))
            {
                user.MfaSecret = Base32Encoding.ToString(KeyGeneration.GenerateRandomKey(20));
                // Persist the new secret
                await authService.UpdateUserAsync(user);
            }

            var issuer = "AspDotNetAuthApp";
            var otpauthUrl = $"otpauth://totp/{issuer}:{Uri.EscapeDataString(user.Username)}" +
                             $"?secret={user.MfaSecret}&issuer={issuer}&digits=6";

            // Generate QR code
            var qrGenerator = new QRCodeGenerator();
            var qrCodeData = qrGenerator.CreateQrCode(otpauthUrl, QRCodeGenerator.ECCLevel.Q);
            var qrCode = new BitmapByteQRCode(qrCodeData);
            var qrCodeBytes = qrCode.GetGraphic(20);

            var base64Qr = Convert.ToBase64String(qrCodeBytes);

            return Ok(new MfaSetupResponseDto
            {
                ManualKey = user.MfaSecret,
                QrCodeImage = $"data:image/png;base64,{base64Qr}"
            });
        }


        [HttpPost("verify-mfa")]
        public async Task<IActionResult> VerifyMfa(VerifyMfaDto request)
        {
            if (string.IsNullOrEmpty(request.Username))
                return BadRequest("Username is required.");

            var tokenResponse = await authService.VerifyMfaAsync(request.Username, request.OtpCode);

            if (tokenResponse == null)
                return Unauthorized("Invalid OTP.");

            return Ok(tokenResponse);
        }

        [HttpPost("verify-email-otp")]
        public async Task<IActionResult> VerifyEmailOtp(VerifyEmailOtpDto request)
        {
            if (string.IsNullOrEmpty(request.Username))
                return BadRequest("Username is required.");

            var user = await authService.GetUserByUsernameAsync(request.Username);
            if (user == null)
                return NotFound("User not found.");

            // Otherwise → validate OTP
            var result = await authService.VerifyEmailOtpAsync(user, request.OtpCode);

            if (result is null)
                return Unauthorized("Invalid or expired OTP.");

            return Ok(result); // returns tokens on success
        }

        [HttpPost("resend-email-otp")]
        public async Task<IActionResult> ResendEmailOtp(ResendEmailOtpDto request)
        {
            if (string.IsNullOrEmpty(request.Username))
                return BadRequest("Username is required.");

            var user = await authService.GetUserByUsernameAsync(request.Username);
            if (user == null)
                return NotFound("User not found.");

            // Generate & send OTP
            var newOtp = await authService.GenerateAndSaveEmailOtpAsync(user);
            await authService.SendOtpEmailAsync(user.Email!, newOtp);

            return Ok(new { message = "EMAIL_OTP_SENT" });
        }

        [HttpPost("refresh-token")]
        public async Task<ActionResult<TokenResponseDto>> RefreshToken(RefreshTokenRequestDto request)
        {
            var result = await authService.RefreshTokenAsync(request);
            if (result is null || result.AccessToken is null || result.RefreshToken is null)
                return Unauthorized("Invalid refresh token.");
            return Ok(result);
            
        }

        [Authorize]
        [HttpGet("me")]
        public IActionResult AuthenticatedOnlyEndpoint()
        {
            return Ok("You are authenticated!");
        }

        [Authorize(Roles = "Admin")]
        [HttpGet("admin-only")]
        public IActionResult AdminOnlyEndpoint()
        {
            return Ok("You are an Admin!");
        }


    }
}
