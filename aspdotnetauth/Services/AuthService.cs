using System.IdentityModel.Tokens.Jwt;
using System.Runtime.Intrinsics.X86;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using aspdotnetauth.Data;
using aspdotnetauth.Entities;
using aspdotnetauth.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;
using OtpNet;
using QRCoder;

namespace aspdotnetauth.Services
{

    public class AuthService(UserDbContext context, IConfiguration configuration) : IAuthService
    {
        //----REGISTER METHOD
        //public async Task<User?> RegisterAsync(UserDto request)
        //{
        //    // Check if user exists
        //    if (await context.Users.AnyAsync(u => u.Username == request.Username))
        //    {
        //        return null;
        //    }

        //    var passwordHasher = new PasswordHasher<User>();

        //    // Create new user
        //    var user = new User
        //    {
        //        Id = Guid.NewGuid(),
        //        Username = request.Username,
        //        Role = request.Role,
        //        PasswordHash = passwordHasher.HashPassword(null!, request.Password),

        //        // Enable MFA by default (optional)
        //        IsMfaEnabled = false,
        //        MfaSecret = Base32Encoding.ToString(KeyGeneration.GenerateRandomKey(20)),
        //        PreferredMfaMethod = request.MfaMethod

        //        //MfaSecret = null      // Not generated yet
        //    };

        //    context.Users.Add(user);
        //    await context.SaveChangesAsync();

        //    // Create related EditableProfile
        //    var profile = new EditableProfile
        //    {
        //        UserId = user.Id,       // Link profile to the newly created user
        //        ProfileImg = string.Empty,
        //        MemberId = string.Empty,
        //        Dob = null,
        //        TitleId = 1,
        //        Residence = string.Empty,
        //        DateJoined = DateTime.UtcNow,
        //        Gender = string.Empty,
        //        Status = string.Empty,
        //        Bio = string.Empty,
        //        CreatedAt = DateTime.UtcNow
        //    };

        //    context.EditableProfiles.Add(profile);
        //    await context.SaveChangesAsync(); // Save the profile

        //    return user;
        //}
        public async Task<User?> RegisterAsync(RegisterUserDto request)
        {
            // 1️⃣ Check if username already exists
            if (await context.Users.AnyAsync(u => u.Username == request.Username))
                return null;

            // 2️⃣ Check if a similar editable profile already exists
            if (!string.IsNullOrWhiteSpace(request.FirstName) && !string.IsNullOrWhiteSpace(request.LastName) && request.Dob != null)
            {
                bool profileExists = await context.EditableProfiles.AnyAsync(p =>
                    ((p.FirstName == request.FirstName && p.Dob == request.Dob) ||
                     (p.LastName == request.LastName && p.Dob == request.Dob))
                );

                if (profileExists)
                {
                    throw new InvalidOperationException("A user profile with the same name and date of birth already exists.");
                }
            }

            using var transaction = await context.Database.BeginTransactionAsync();

            try
            {
                var passwordHasher = new PasswordHasher<User>();

                var user = new User
                {
                    Id = Guid.NewGuid(),
                    Username = request.Username,
                    Role = request.Role,
                    PasswordHash = passwordHasher.HashPassword(null!, request.Password),
                    IsMfaEnabled = false,
                    MfaSecret = Base32Encoding.ToString(KeyGeneration.GenerateRandomKey(20)),
                    PreferredMfaMethod = request.MfaMethod
                };

                context.Users.Add(user);
                await context.SaveChangesAsync();

                var profile = new EditableProfile
                {
                    UserId = user.Id,
                    FirstName = request.FirstName ?? string.Empty,
                    LastName = request.LastName ?? string.Empty,
                    ProfileImg = request.ProfileImg ?? string.Empty,
                    MemberId = request.MemberId ?? string.Empty,
                    Dob = request.Dob,
                    TitleId = request.TitleId ?? 1,
                    Residence = request.Residence ?? string.Empty,
                    DateJoined = request.DateJoined ?? DateTime.UtcNow,
                    Gender = request.Gender ?? string.Empty,
                    Status = request.Status ?? "Active",
                    Bio = request.Bio ?? string.Empty,
                    CreatedAt = DateTime.UtcNow
                };

                context.EditableProfiles.Add(profile);
                await context.SaveChangesAsync();

                await transaction.CommitAsync();
                return user;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }
        public async Task<TokenResponseDto?> LoginAsync(UserDto request)
        {
            var user = await context.Users.FirstOrDefaultAsync(u => u.Username == request.Username);
            if (user is null)
                return null;

            // Verify password
            var result = new PasswordHasher<User>().VerifyHashedPassword(user, user.PasswordHash, request.Password);
            Console.WriteLine($"Password verification result: {result}");
            if (result == PasswordVerificationResult.Failed)
                return null;

            // Handle MFA if required
            if (user.IsMfaRequired)
            {
                if (user.PreferredMfaMethod == "Authenticator" && !user.IsMfaEnabled && user.IsMfaRequired)
                {
                    //if (!user.IsMfaEnabled)
                    // {

                    return new TokenResponseDto
                    {
                        Message = "MFA_SETUP_REQUIRED",
                        AccessToken = null,
                        RefreshToken = null,
                        Username = user.Username,
                        IsMfaEnabled = false,
                        IsMfaRequired = true
                    };
                }
                else if (user.PreferredMfaMethod == "Authenticator" && user.IsMfaEnabled && user.IsMfaRequired)
                {
                    return new TokenResponseDto
                    {
                        Message = "OTP_REQUIRED",
                        AccessToken = null,
                        RefreshToken = null,
                        Username = user.Username,
                        IsMfaEnabled = true,
                        IsMfaRequired = true
                    };
                }
                else if (user.PreferredMfaMethod == "Email")
                {
                   var otp = await GenerateAndSaveEmailOtpAsync(user); // send OTP
                    await SendOtpEmailAsync(user.Email, otp);
    
                    return new TokenResponseDto
                    {
                        Message = "EMAIL_OTP_SENT",
                        AccessToken = null,
                        RefreshToken = null,
                        Username = user.Username,
                        IsMfaEnabled = user.IsMfaEnabled,
                        IsMfaRequired = true
                    };
                }
            }

            // No MFA required → issue tokens
            return await CreateTokenResponse(user);
        }



        public async Task<User?> GetUserByUsernameAsync(string username)
        {
            if (string.IsNullOrWhiteSpace(username)) return null;

            return await context.Users
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.Username == username);
        }
        public async Task<TokenResponseDto> CreateTokenResponse(User? user)
        {
            if (user is null) throw new ArgumentNullException(nameof(user));

            return new TokenResponseDto
            {

                AccessToken = CreateToken(user),
                RefreshToken = await GenerateAndSaveRefreshTokenAsync(user),
                Message = "OTP_VERIFIED"
            };
        }

        public async Task<TokenResponseDto?> VerifyMfaAsync(string username, string otpCode)
        {
            if (string.IsNullOrWhiteSpace(otpCode))
                return null;

            var user = await context.Users.FirstOrDefaultAsync(u => u.Username == username);
            if (user == null || string.IsNullOrWhiteSpace(user.MfaSecret))
                return null;

            var totp = new Totp(Base32Encoding.ToBytes(user.MfaSecret));

            // Verify OTP with ±1 time-step window
            var isValid = totp.VerifyTotp(otpCode, out _, new VerificationWindow(1, 1));
            if (!isValid)
                return null;

            // First-time setup: enable MFA
            if (!user.IsMfaEnabled)
            {
                user.IsMfaEnabled = true;
                await context.SaveChangesAsync();
            }

            // ✅ Only issue tokens when MFA succeeds
            return await CreateTokenResponse(user);
        }




        public async Task<TokenResponseDto?> RefreshTokenAsync(RefreshTokenRequestDto request)
        {
            var user = await validateRefreshTokenAsync(request.UserId, request.RefreshToken);
            if (user is null)
                return null;
            return await CreateTokenResponse(user);
        }

        private async Task<User?> validateRefreshTokenAsync(Guid userId, string RefreshToken)
        {
            var user = await context.Users.FindAsync(userId);
            if (user == null || user.RefreshToken != RefreshToken || user.RefreshTokenExpiryTime <= DateTime.UtcNow)
            {
                return null;
            }

            return user;
        }

        private string GenerateRefreshToken()
        {
            var randomNumber = new byte[32];
            using var rng = RandomNumberGenerator.Create();
            rng.GetBytes(randomNumber);
            return Convert.ToBase64String(randomNumber);
        }

        private async Task<string> GenerateAndSaveRefreshTokenAsync(User user)
        {
            var refreshToken = GenerateRefreshToken();
            user.RefreshToken = refreshToken;
            user.RefreshTokenExpiryTime = DateTime.UtcNow.AddDays(7);
            await context.SaveChangesAsync();
            return refreshToken;
        }

        private string CreateToken(User user)
        {
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, user.Username),
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Role, user.Role),

                 // Add MFA info
                new Claim("IsMfaEnabled", user.IsMfaEnabled.ToString()),
                new Claim("IsMfaRequired", user.IsMfaRequired.ToString())
            };

            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(configuration.GetValue<string>("AppSettings:Token")!)
                );

            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha512);

            var tokenDescriptor = new JwtSecurityToken(
                issuer: configuration.GetValue<string>("AppSettings:Issuer"),
                audience: configuration.GetValue<string>("AppSettings:Audience"),
                claims: claims,
                expires: DateTime.UtcNow.AddDays(1),
                signingCredentials: creds
                );

            return new JwtSecurityTokenHandler().WriteToken(tokenDescriptor);
        }

        public async Task UpdateUserAsync(User user)
        {
            context.Users.Update(user);
            await context.SaveChangesAsync();
        }
        private string GenerateEmailOtp()
        {
            var random = new Random();
            return random.Next(100000, 999999).ToString();
        }

        // Save OTP and expiry in database
        public async Task<string> GenerateAndSaveEmailOtpAsync(User user)
        {
            var otp = GenerateEmailOtp();
            user.EmailOtp = otp;
            user.EmailOtpExpiry = DateTime.UtcNow.AddMinutes(5);

            context.Users.Update(user); // ensure EF is tracking changes
            await context.SaveChangesAsync();

            return otp;
        }


        // Verify OTP
        // Verify Email OTP and return tokens if valid
        public async Task<TokenResponseDto?> VerifyEmailOtpAsync(User user, string? otp)
        {
            if (string.IsNullOrEmpty(otp))
            {
                return new TokenResponseDto
                {
                    Message = "No OTP provided.",
                    AccessToken = null,
                    RefreshToken = null,
                    Username = user.Username,
                    IsMfaEnabled = user.IsMfaEnabled,
                    IsMfaRequired = user.IsMfaRequired
                };
            }

            // Validate OTP
            if (string.IsNullOrEmpty(user.EmailOtp) || user.EmailOtpExpiry == null)
                return null;

            var isValid = user.EmailOtp == otp && user.EmailOtpExpiry > DateTime.UtcNow;
            if (!isValid)
                return null;

            // Clear OTP after use
            user.EmailOtp = null;
            user.EmailOtpExpiry = null;
            await context.SaveChangesAsync();

            // ✅ Issue tokens after successful verification
            return await CreateTokenResponse(user);
        }


        // Placeholder to send email OTP
        public async Task SendOtpEmailAsync(string email, string otp)
        {
            try
            {
                var message = new MimeMessage();
                message.From.Add(new MailboxAddress("Simply_Accounting", "no_reply@nexgbits.com"));
                message.To.Add(new MailboxAddress("", email));
                message.Subject = "Your OTP Code";
                message.Body = new TextPart("plain")
                {
                    Text = $"Your OTP is {otp}. Expires in 5 minutes."
                };

                using var client = new SmtpClient();
                await client.ConnectAsync("mail.nexgbits.com", 465, SecureSocketOptions.SslOnConnect);
                await client.AuthenticateAsync("valentine.akem@nexgbits.com", "+Laravan2010");
                await client.SendAsync(message);
                await client.DisconnectAsync(true);
            }
            catch (Exception ex)
            {
                // Log or throw
                Console.WriteLine($"Email sending failed: {ex.Message}");
                throw;
            }
        }
    }
}
