using aspdotnetauth.Models;

namespace aspdotnetauth.Services
{
    public interface IGeneralLedgerService
    {
        Task<IEnumerable<GeneralLedgerDto>> GetAllAsync();
        Task<GeneralLedgerDto> GetByIdAsync(int id);
        Task<GeneralLedgerDto> CreateAsync(GeneralLedgerDto dto);
        Task<GeneralLedgerDto?> UpdateAsync(int id, GeneralLedgerDto dto);
        Task<bool> DeleteAsync(int id);
    }
}
