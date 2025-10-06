using aspdotnetauth.Models;

namespace aspdotnetauth.Services
{
    public interface IGeneralLedgerService
    {
        Task<IEnumerable<GeneralLedgerDto>> GetAllAsync();
        Task<GeneralLedgerDto> GetByIdAsync(int id);
        Task<BulkInsertSummaryDto> CreateBulkAsync(List<GeneralLedgerAddDto> dtos);
        Task<string?> UpdateAsync(int id, GeneralLedgerAddDto dto);
        Task<bool> DeleteAsync(int id);
    }
}
