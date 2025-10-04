namespace aspdotnetauth.Models
{
    public class VerifyMfaDto
    {
        public string Username { get; set; } = string.Empty;
        public string OtpCode { get; set; } = string.Empty;

    }
}
