using aspdotnetauth.Entities;

namespace aspdotnetauth.Models
{
    public class MainmenuItemAddDto
    {
        public int Id { get; set; }
        public string SMenuSubDesc { get; set; } = string.Empty;
        public string SMenuSubDescFr { get; set; } = string.Empty;

        public string UrlLink { get; set; } = string.Empty;

        public int MainMenuId { get; set; }

        public string Icon { get; set; } = string.Empty;
    }
}
