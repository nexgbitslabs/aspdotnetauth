using aspdotnetauth.Entities;

namespace aspdotnetauth.Models
{
    public class MajorAccountDto
    {
        public int Id { get; set; }
        public int MacChdNo { get; set; }
        public string MacChdDesc { get; set; } = string.Empty;
        public int MacCOrder { get; set; }
    }
}
