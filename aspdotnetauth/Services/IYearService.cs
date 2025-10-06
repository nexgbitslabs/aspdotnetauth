using aspdotnetauth.Models;

namespace aspdotnetauth.Services
{
    public interface IYearService
    {
        Task<IEnumerable<YearsDto>> GetAllAsync();
        Task<YearsDto?> GetByIdAsync(int id);

        // Return both inserted and skipped records
        Task<(List<YearsDto> inserted, List<YearsDto> skipped)> CreateBulkAsync(List<YearsDto> dtos);

        Task<YearsDto?> UpdateAsync(int id, YearsDto dto);
        Task<bool> DeleteAsync(int id);

        Task<IEnumerable<YearsDto>> SearchAsync(string query);
    }
}

