namespace aspdotnetauth.Entities
{
    public class MainmenuItem
    {
        public int Id { get; set; }
        public string SMenuSubDesc { get; set; } = string.Empty;

        public string SMenuSubDescFr { get; set; } = string.Empty;

        public string UrlLink { get; set; } = string.Empty;

        public string Icon { get; set; } = string.Empty;

        public int MainMenuId { get; set; }

        public MainMenu? MainMenu { get; set; }

        
    }
}
