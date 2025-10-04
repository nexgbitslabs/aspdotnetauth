using aspdotnetauth.Entities;

namespace aspdotnetauth.Models
{
    public class AddUpdateGeneralLedgerDto
    {
        public int Id { get; set; }
        //public Guid LedgerGuid { get; set; } = Guid.NewGuid(); // Unique identifier (optional)
        public int TransactionId { get; set; }
        public string GlTransDesc { get; set; } = string.Empty;
        public Guid UserId { get; set; }

        public int OpTypeId { get; set; }
        public DateTime GlTransDate { get; set; }
        public Guid GlStaffId { get; set; }
        public Guid GlMember { get; set; }
        public DateTime GlPostingDate { get; set; }
        public decimal GlDebitAmt { get; set; }
        public decimal GlCreditAmt { get; set; }
        public decimal GlBalance { get; set; }
        public int GlFiscalYear { get; set; }

        public int GlProjectCode { get; set; }
        public DateTime GlTimestamp { get; set; } = DateTime.UtcNow;
    }
}
