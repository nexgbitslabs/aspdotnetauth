using aspdotnetauth.Models;

namespace aspdotnetauth.Services
{
    public interface IMajorAccountService
    {
        Task<IEnumerable<MajorAccountDto>> GetAllAsync();
        Task<MajorAccountDto?> GetByIdAsync(int id);

        // <- Return a tuple of inserted and skipped
        Task<(List<MajorAccountDto> inserted, List<MajorAccountDto> skipped)> CreateBulkAsync(List<MajorAccountDto> dtos);

        Task<MajorAccountDto?> UpdateAsync(int id, MajorAccountDto dto);
        Task<bool> DeleteAsync(int id);

        Task<IEnumerable<MajorAccountDto>> SearchAsync(string query);

    }
}
