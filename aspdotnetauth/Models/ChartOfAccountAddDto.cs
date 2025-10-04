using aspdotnetauth.Entities;

namespace aspdotnetauth.Models
{
    public class ChartOfAccountAddDto
    {
        public int Id { get; set; }
        public int AccNo { get; set; }
        public string AccDesc { get; set; } = string.Empty;
        public int MajorAccountId { get; set; }
        public int AccOrder { get; set; }
    }
}
