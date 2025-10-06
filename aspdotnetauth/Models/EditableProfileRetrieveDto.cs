namespace aspdotnetauth.Models
{
    public class EditableProfileRetrieveDto
    {
    public int Id { get; set; }
    public Guid UserId { get; set; }
    public string UserName { get; set; } = string.Empty;   // from User
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;    
    public int TitleId { get; set; }
    public string Title { get; set; } = string.Empty;      // from JobTitle
    public string ProfileImg { get; set; } = string.Empty;
    public string MemberId { get; set; } = string.Empty;
    public DateTime? Dob { get; set; }
    public string Residence { get; set; } = string.Empty;
    public DateTime? DateJoined { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public DateTime? DeathDate { get; set; }
    public string Gender { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string Bio { get; set; } = string.Empty;
    }
}
