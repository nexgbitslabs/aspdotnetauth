namespace aspdotnetauth.Models
{
    public class BulkInsertSummaryDto
    {
        public string Message { get; set; } = string.Empty;
        public int InsertedCount { get; set; }
        public List<MemberSummaryDto> AffectedMembers { get; set; } = new();
    }
}
