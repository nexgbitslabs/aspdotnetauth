using aspdotnetauth.Models;

namespace aspdotnetauth.Services
{
    public interface IProjectCodeService
    {
        Task<IEnumerable<ProjectCodesDto>> GetAllAsync();
        Task<ProjectCodesDto?> GetByIdAsync(int id);
        Task<ProjectCodesDto> CreateAsync(ProjectCodesDto dto);
        Task<ProjectCodesDto?> UpdateAsync(int id, ProjectCodesDto dto);
        Task<bool> DeleteAsync(int id);

        Task<IEnumerable<ProjectCodesDto>> SearchAsync(string query);
    }
}
