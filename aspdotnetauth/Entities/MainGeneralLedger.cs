namespace aspdotnetauth.Entities
{
    public class MainGeneralLedger
    {
        public int Id {  get; set; }
        //public Guid LedgerGuid { get; set; } = Guid.NewGuid(); // Unique identifier (optional)
        public int TransactionId { get; set; }
        public string GlTransDesc { get; set; } = string.Empty;
        public int GlMainAccountId { get; set; }
        public MajorAccount? MajorAccount { get; set; }
        public int GlSubAccountId { get; set; }
        public ChartOfAccount? ChartOfAccount { get; set; }
        public int GlAccOpsType { get; set; }
        public AccountOpsType? AccountOpsType { get; set; }
        public DateTime GlTransDate { get; set; }
        public Guid GlStaffId { get; set; }
        public User? User { get; set; }

        public string ProjectId { get; set; } = string.Empty;

        public ProjectCodes? ProjectCodes { get; set; }
        public DateTime GlPostingDate { get; set; }
        public decimal GlDebitAmt { get; set; }
        public decimal GlCreditAmt { get; set; }
        public decimal GClosingBalance { get; set; }
        public int GlFiscalYear { get; set; }
        public DateTime GlTimestamp { get; set; } = DateTime.UtcNow;
    }
}
