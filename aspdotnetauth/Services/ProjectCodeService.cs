using aspdotnetauth.Data;
using aspdotnetauth.Entities;
using aspdotnetauth.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using OtpNet;

namespace aspdotnetauth.Services
{
    public class ProjectCodeService : IProjectCodeService
    {
        private readonly UserDbContext _context;

        public ProjectCodeService(UserDbContext context)
        {
            _context = context;
        }

        // Get all project codes
        public async Task<IEnumerable<ProjectCodesDto>> GetAllAsync()
        {
            return await _context.ProjectCodes
                .AsNoTracking()
                .OrderBy(pc => pc.ProjOrder)
                .Select(pc => new ProjectCodesDto
                {
                    Id = pc.Id,
                    ProjectCodeId = pc.ProjectCodeId,
                    ProjectDesc = pc.ProjectDesc,
                    ProjOrder = pc.ProjOrder
                })
                .ToListAsync();
        }

        // Get project code by ID
        public async Task<ProjectCodesDto?> GetByIdAsync(int id)
        {
            var pc = await _context.ProjectCodes
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.Id == id);

            if (pc == null) return null;

            return new ProjectCodesDto
            {
                Id = pc.Id,
                ProjectCodeId = pc.ProjectCodeId,
                ProjectDesc = pc.ProjectDesc,
                ProjOrder = pc.ProjOrder
            };
        }

        // Create new project code
        public async Task<ProjectCodesDto> CreateAsync(ProjectCodesDto dto)
        {
            var entity = new ProjectCodes
            {      
                ProjectCodeId = dto.ProjectCodeId,
                ProjectDesc = dto.ProjectDesc,
                ProjOrder = dto.ProjOrder
            };

            _context.ProjectCodes.Add(entity);
            await _context.SaveChangesAsync();

        
            return dto;
        }

        // Update existing project code
        public async Task<ProjectCodesDto?> UpdateAsync(int id, ProjectCodesDto dto)
        {
            var entity = await _context.ProjectCodes.FindAsync(id);
            if (entity == null) return null;

            entity.ProjectDesc = dto.ProjectDesc;
            entity.ProjOrder = dto.ProjOrder;

            await _context.SaveChangesAsync();
            return dto;
        }

        // Delete project code
        public async Task<bool> DeleteAsync(int id)
        {
            var entity = await _context.ProjectCodes.FindAsync(id);
            if (entity == null) return false;

            _context.ProjectCodes.Remove(entity);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<ProjectCodesDto>> SearchAsync(string query)
        {
            if (string.IsNullOrWhiteSpace(query) || query.Length < 2)
            {
                return Enumerable.Empty<ProjectCodesDto>();
            }

            return await _context.ProjectCodes
                .AsNoTracking()
                .Where(mj => EF.Functions.Like(mj.ProjectCodeId, $"%{query}%")
                          || EF.Functions.Like(mj.ProjectDesc, $"%{query}%"))
                .OrderBy(mj => mj.Id)
                .Take(20)
                .Select(mj => new ProjectCodesDto
                {
                    Id = mj.Id,
                    ProjectCodeId = mj.ProjectCodeId,
                    ProjectDesc = mj.ProjectDesc,
                })
                .ToListAsync();
        }
    }
}
