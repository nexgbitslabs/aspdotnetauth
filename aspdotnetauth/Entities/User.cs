namespace aspdotnetauth.Entities
{
    public class User
    {
        public Guid Id { get; set; }
        public string Username { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;

        public string Role { get; set; } = string.Empty;

        public string RefreshToken { set; get; } = string.Empty;

        public DateTime? RefreshTokenExpiryTime { set; get; }

        // MFA support
        public bool IsMfaEnabled { get; set; } = false;
        public bool IsMfaRequired { get; set; } = false;
        public string? MfaSecret { get; set; } // Base32 secret for TOTP

        // Email OTP support
        public string? Email { get; set; }
        public string? EmailOtp { get; set; }
        public DateTime? EmailOtpExpiry { get; set; }

        public string? PreferredMfaMethod { get; set; } // "Authenticator" or "Email"
    }
}
