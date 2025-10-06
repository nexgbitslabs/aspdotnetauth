namespace aspdotnetauth.Models
{
    public class RegisterUserDto
    {
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string Role { get; set; } = "User";
        public string MfaMethod { get; set; } = "email";

        // Editable Profile Fields
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? ProfileImg { get; set; }
        public string? MemberId { get; set; }
        public DateTime? Dob { get; set; }
        public int? TitleId { get; set; }
        public string? Residence { get; set; }
        public DateTime? DateJoined { get; set; }
        public string? Gender { get; set; }
        public string? Status { get; set; }
        public string? Bio { get; set; }
    }
}
