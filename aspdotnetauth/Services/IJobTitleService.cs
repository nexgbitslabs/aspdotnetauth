using aspdotnetauth.Models;

namespace aspdotnetauth.Services
{
    public interface IJobTitleService
    {
        Task<IEnumerable<JobTitleDto>> GetAllAsync();
        Task<JobTitleDto?> GetByIdAsync(int id);

        // <- Return a tuple of inserted and skipped
        Task<(List<JobTitleDto> inserted, List<JobTitleDto> skipped)> CreateBulkAsync(List<JobTitleDto> dtos);

        Task<JobTitleDto?> UpdateAsync(int id, JobTitleDto dto);
        Task<bool> DeleteAsync(int id);

        Task<IEnumerable<JobTitleDto>> SearchAsync(string query);


    }
}
