using aspdotnetauth.Models;

namespace aspdotnetauth.Services
{
    public interface IChartOfAccountService
    {
        Task<IEnumerable<ChartofAccountDto>> GetAllAsync();
        Task<ChartofAccountDto?> GetByIdAsync(int id);

        // <- Return a tuple of inserted and skipped
        Task<(List<ChartofAccountDto> inserted, List<ChartOfAccountAddDto> skipped)> CreateBulkAsync(List<ChartOfAccountAddDto> dtos);

        Task<ChartOfAccountAddDto?> UpdateAsync(int id, ChartOfAccountAddDto dto);
        Task<bool> DeleteAsync(int id);

        Task<IEnumerable<ChartofAccountDto>> SearchAsync(string query);
    }
}
