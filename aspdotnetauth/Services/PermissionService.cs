using aspdotnetauth.Data;
using aspdotnetauth.Entities;
using Microsoft.EntityFrameworkCore;

namespace aspdotnetauth.Services
{
    public class PermissionService : IPermissionService
    {
        private readonly UserDbContext _context;

        public PermissionService(UserDbContext context)
        {
            _context = context;
        }

        public async Task<Permission> CreateAsync(Permission permission)
        {
            _context.Permissions.Add(permission);
            await _context.SaveChangesAsync();
            return permission;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var entity = await _context.Permissions.FindAsync(id);
            if (entity == null) return false;

            _context.Permissions.Remove(entity);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<IEnumerable<Permission>> GetAllAsync()
        {
            return await _context.Permissions.AsNoTracking().ToListAsync();
        }

        public async Task<Permission?> GetByIdAsync(int id)
        {
            return await _context.Permissions.AsNoTracking().FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<bool> HasPermissionAsync(string role, string table, string action)
        {
            var permission = await _context.Permissions
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.Role == role && p.TableName == table);

            if (permission == null) return false;

            return action.ToLower() switch
            {
                "read" => permission.CanRead,
                "write" => permission.CanWrite,
                "delete" => permission.CanDelete,
                _ => false
            };
        }

        public async Task<bool> UpdateAsync(Permission permission)
        {
            var existing = await _context.Permissions.FindAsync(permission.Id);
            if (existing == null) return false;

            existing.Role = permission.Role;
            existing.TableName = permission.TableName;
            existing.CanRead = permission.CanRead;
            existing.CanWrite = permission.CanWrite;
            existing.CanDelete = permission.CanDelete;

            _context.Permissions.Update(existing);
            return await _context.SaveChangesAsync() > 0;
        }
    }
}
