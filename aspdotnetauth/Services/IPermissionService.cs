using aspdotnetauth.Entities;

namespace aspdotnetauth.Services
{
    public interface IPermissionService
    {
        Task<bool> HasPermissionAsync(string role, string table, string action);
        // CRUD methods
        Task<IEnumerable<Permission>> GetAllAsync();
        Task<Permission?> GetByIdAsync(int id);
        Task<Permission> CreateAsync(Permission permission);
        Task<bool> UpdateAsync(Permission permission);
        Task<bool> DeleteAsync(int id);
    }
}
