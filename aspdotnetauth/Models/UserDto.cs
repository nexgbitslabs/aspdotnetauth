namespace aspdotnetauth.Models
{
    public class UserDto
    {
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string? Role { get; set; } = string.Empty;
        public string? OtpCode { get; set; } // Optional
        public string? MfaMethod { get; set; } // Selected MFA method
    }
}
