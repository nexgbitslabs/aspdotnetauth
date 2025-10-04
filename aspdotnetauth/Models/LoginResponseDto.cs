namespace aspdotnetauth.Models
{
    public class LoginResponseDto
    {
        public string? AccessToken { get; set; }
        public string? RefreshToken { get; set; }

        // For first-time MFA setup
        public bool MfaSetupRequired { get; set; } = false;
        public string? ManualKey { get; set; }
        public string? QrCodeImage { get; set; }

        // MFA status
        public bool IsMfaRequired { get; set; } = false;
        public bool IsMfaEnabled { get; set; } = false;
    }


}
