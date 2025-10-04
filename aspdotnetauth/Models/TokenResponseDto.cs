namespace aspdotnetauth.Models
{
    public class TokenResponseDto
    {
        public required string? AccessToken {  get; set; } = string.Empty;
        public required string? RefreshToken { get; set; } = string.Empty;
        public bool IsMfaEnabled { get; set; } = false;
        public bool IsMfaRequired { get; set; } = false;
        public string Username { get; set; } = string.Empty;

        // Add this:
        public string? Message { get; set; }

    }
}
