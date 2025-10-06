using aspdotnetauth.Entities;
using aspdotnetauth.Models;

namespace aspdotnetauth.Services
{
    public interface IAuthService
    {
        Task<User?> RegisterAsync(RegisterUserDto request);
        Task<TokenResponseDto?> LoginAsync(UserDto request);

        Task<TokenResponseDto?> RefreshTokenAsync(RefreshTokenRequestDto request);

        Task<User?> GetUserByUsernameAsync(string username);

        // Updated MFA signatures
        Task<TokenResponseDto?> VerifyMfaAsync(string username, string otpCode);
        Task<TokenResponseDto?> VerifyEmailOtpAsync(User user, string? otp);

        // Email OTP helper
        Task<string> GenerateAndSaveEmailOtpAsync(User user);

        Task UpdateUserAsync(User user);

        Task SendOtpEmailAsync(string email, string otp);

    }
}
