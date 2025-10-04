namespace aspdotnetauth.Models
{
    public class ProjectCodesDto
    {
        public int Id { get; set; }
        public string ProjectCodeId { get; set; } = string.Empty;
        public string ProjectDesc { get; set; } = string.Empty;
        public int ProjOrder { get; set; }
    }
}
