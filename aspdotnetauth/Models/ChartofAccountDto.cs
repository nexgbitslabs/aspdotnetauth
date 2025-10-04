using aspdotnetauth.Entities;

namespace aspdotnetauth.Models
{
    public class ChartofAccountDto
    {
        public int Id { get; set; }
        public int AccNo { get; set; }
        public string AccDesc { get; set; } = string.Empty;
        public int MajorAccountId { get; set; }
        public MajorAccount? MajorAccount { get; set; } // navigation property
        public int AccOrder { get; set; }
    }
}
