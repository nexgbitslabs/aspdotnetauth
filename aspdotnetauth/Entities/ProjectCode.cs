namespace aspdotnetauth.Entities
{
    public class ProjectCodes
    {
        public int Id { get; set; }
        public string ProjectCodeId { get; set; } = string.Empty;
        public string ProjectDesc { get; set; } = string.Empty;
        public int ProjOrder { get; set; }
    }
}
