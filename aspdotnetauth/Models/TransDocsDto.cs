using aspdotnetauth.Entities;

namespace aspdotnetauth.Models
{
    public class TransDocsDto
    {
        public int Id { get; set; }
        public string SubAccDocDesc { get; set; } = string.Empty;
        public string SubAccDocPath { get; set; } = string.Empty;
        public string SubAccDocRef { get; set; } = string.Empty;
        public int TransactionId { get; set; }
        public GeneralLedger? GeneralLedger { get; set; }
    }
}
