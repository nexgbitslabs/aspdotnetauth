namespace aspdotnetauth.Models
{
    public class MfaSetupResponseDto
    {
        public string ManualKey { get; set; } = string.Empty;   // For manual entry
        public string QrCodeImage { get; set; } = string.Empty; // Base64 QR code image
    }
}
