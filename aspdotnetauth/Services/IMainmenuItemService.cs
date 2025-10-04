using aspdotnetauth.Models;

namespace aspdotnetauth.Services
{
    public interface IMainmenuItemService
    {
        Task<IEnumerable<MainmenuItemDto>> GetAllAsync();
        Task<MainmenuItemDto?> GetByIdAsync(int id);

        // <- Return a tuple of inserted and skipped
        Task<(List<MainmenuItemDto> inserted, List<MainmenuItemAddDto> skipped)> CreateBulkAsync(List<MainmenuItemAddDto> dtos);

        Task<MainmenuItemDto?> UpdateAsync(int id, MainmenuItemAddDto dto);
        Task<bool> DeleteAsync(int id);
    }
}
