using aspdotnetauth.Models;

namespace aspdotnetauth.Services
{
    public interface ITransTypeService
    {
        Task<IEnumerable<TransTypeDto>> GetAllAsync();
        Task<TransTypeDto?> GetByIdAsync(int id);

        // <- Return a tuple of inserted and skipped
        Task<(List<TransTypeDto> inserted, List<TransTypeDto> skipped)> CreateBulkAsync(List<TransTypeDto> dtos);

        Task<TransTypeDto?> UpdateAsync(int id, TransTypeDto dto);
        Task<bool> DeleteAsync(int id);

        Task<IEnumerable<TransTypeDto>> SearchAsync(string query);
    }
}
