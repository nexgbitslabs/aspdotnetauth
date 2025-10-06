using aspdotnetauth.Data;
using aspdotnetauth.Entities;
using aspdotnetauth.Models;
using Microsoft.EntityFrameworkCore;

namespace aspdotnetauth.Services
{
    public class JobTitleService : IJobTitleService
    {
        private readonly UserDbContext _context;

        public JobTitleService(UserDbContext context)
        {
            _context = context;
        }
    
        public async Task<IEnumerable<JobTitleDto>> GetAllAsync()
        {
            return await _context.JobTitles
                .AsNoTracking()
                .OrderBy(jb => jb.Id)
                .Select(jb => new JobTitleDto
            {
                Id = jb.Id,
                TitleCode = jb.TitleCode,
                TitleDesc = jb.TitleDesc

            }).ToListAsync();
        }

        public async Task<JobTitleDto?> GetByIdAsync(int id)
        {
            var jt = await _context.JobTitles
                .AsNoTracking()
                .FirstOrDefaultAsync(j => j.Id == id);

            if(jt == null)
            {
                return null;
            }

            return new JobTitleDto { 
                Id = jt.Id,
                TitleCode = jt.TitleCode, 
                TitleDesc = jt.TitleDesc 
            };
        }
        public async Task<(List<JobTitleDto> inserted, List<JobTitleDto> skipped)> CreateBulkAsync(List<JobTitleDto> dtos)
        {
            var inserted = new List<JobTitleDto>();
            var skipped = new List<JobTitleDto>();
            foreach (var dto in dtos)
            {
                // Check if record already exists
                var existing = await _context.JobTitles
                    .FirstOrDefaultAsync(y => y.TitleCode == dto.TitleCode);

                if (existing != null)
                {
                    // Track skipped record
                    skipped.Add(new JobTitleDto
                    {
                        Id = existing.Id,
                        TitleCode = existing.TitleCode,
                        TitleDesc = existing.TitleDesc
                    });
                    continue;
                }

                var entity = new JobTitle
                {
                    TitleCode = dto.TitleCode,
                    TitleDesc = dto.TitleDesc
                };

                _context.JobTitles.Add(entity);
                await _context.SaveChangesAsync();

                inserted.Add(new JobTitleDto
                {
                    Id = entity.Id,
                    TitleCode = entity.TitleCode,
                    TitleDesc = entity.TitleDesc
                });
            }

            return (inserted, skipped);
        }
        

        public async Task<JobTitleDto?> UpdateAsync(int id, JobTitleDto dto)
        {
            var entity = await _context.JobTitles.FindAsync(id);   
            if (entity == null) return null;

            entity.TitleCode = dto.TitleCode;
            entity.TitleDesc = dto.TitleDesc;

            await _context.SaveChangesAsync();  
            return dto;
        }
        public async Task<bool> DeleteAsync(int id)
        {
            var entity = await _context.JobTitles.FindAsync(id);
            if (entity == null) return false;

            _context.JobTitles.Remove(entity);
            await _context.SaveChangesAsync();
            return true;    
        }

        public async Task<IEnumerable<JobTitleDto>> SearchAsync(string query)
        {
            if (string.IsNullOrWhiteSpace(query) || query.Length < 2)
            {
                return Enumerable.Empty<JobTitleDto>();
            }

            return await _context.JobTitles
                .AsNoTracking()
                .Where(mj => EF.Functions.Like(mj.Id.ToString(), $"%{query}%")
                          || EF.Functions.Like(mj.TitleDesc, $"%{query}%"))
                .OrderBy(mj => mj.Id)
                .Take(20)
                .Select(mj => new JobTitleDto
                {
                    Id = mj.Id,
                    TitleDesc = mj.TitleDesc,
                    TitleCode = mj.TitleCode
                })
                .ToListAsync();
        }
    }
}
