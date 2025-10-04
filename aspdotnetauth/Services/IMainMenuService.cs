using aspdotnetauth.Models;

namespace aspdotnetauth.Services
{
    public interface IMainMenuService
    {
        Task<IEnumerable<MainMenuDto>> GetAllAsync();
        Task<MainMenuDto?> GetByIdAsync(int id);

        // <- Return a tuple of inserted and skipped
        Task<(List<MainMenuDto> inserted, List<MainMenuDto> skipped)> CreateBulkAsync(List<MainMenuDto> dtos);

        Task<MainMenuDto?> UpdateAsync(int id, MainMenuDto dto);
        Task<bool> DeleteAsync(int id);
    }
}
