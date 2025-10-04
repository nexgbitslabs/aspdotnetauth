using aspdotnetauth.Models;

namespace aspdotnetauth.Services
{
    public interface IAccountOpsTypeService
    {
        Task<IEnumerable<AccountOpsTypeDto>> GetAllAsync();
        Task<AccountOpsTypeDto?> GetByIdAsync(int id);
        Task<AccountOpsTypeDto> CreateAsync(AccountOpsTypeDto dto);
        Task<AccountOpsTypeDto?> UpdateAsync(int id, AccountOpsTypeDto dto);
        Task<bool> DeleteAsync(int id);
    }
}
