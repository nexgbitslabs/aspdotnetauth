namespace aspdotnetauth.Entities
{
    public class EditableProfile
    {
        public int Id { get; set; }
        public Guid UserId { get; set; }
        public User User { get; set; } = null!;

        public string FirstName { get; set; } = string.Empty;

        public string LastName { get; set; } = string.Empty;
        public string ProfileImg { get; set; } = string.Empty;
        public string MemberId { get; set; } = string.Empty;
        public DateTime? Dob { get; set; }
        public int TitleId { get; set; }
        public JobTitle? Title { get; set; } // Navigation property
        public string Residence { get; set; } = string.Empty;
        public DateTime? DateJoined { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
        public DateTime? DeathDate { get; set; }
        public string Gender { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public string Bio { get; set; } = string.Empty;
    }
}
