namespace aspdotnetauth.Entities
{
    public class Permission
    {
        public int Id { get; set; }
        public string Role { get; set; } = string.Empty;       // e.g., Admin, Editor, SuperUser
        public string TableName { get; set; } = string.Empty; // e.g., GeneralLedger, Users
        public bool CanRead { get; set; } = false;
        public bool CanWrite { get; set; } = false;
        public bool CanDelete { get; set; } = false;
    }
}
