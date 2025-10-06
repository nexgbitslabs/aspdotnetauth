using System.Security.Cryptography.X509Certificates;

namespace aspdotnetauth.Models
{
    public class UserSearchDto
    {
        public string Username { get; set; } = string.Empty;
        public Guid? Id { get; set; }

        public EditableProfileAddDto EditableProfile { get; set; }

    }
}
