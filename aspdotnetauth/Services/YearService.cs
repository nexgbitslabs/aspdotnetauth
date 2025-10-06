using aspdotnetauth.Data;
using aspdotnetauth.Entities;
using aspdotnetauth.Models;
using Microsoft.EntityFrameworkCore;

namespace aspdotnetauth.Services
{
    public class YearService : IYearService
    {
        private readonly UserDbContext _context;

        public YearService(UserDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<YearsDto>> GetAllAsync()
        {
            return await _context.Years
                .AsNoTracking()
                .OrderBy(jb => jb.Id)
                .Select(jb => new YearsDto
                {
                    Id = jb.Id,
                    YearDesc = jb.YearDesc,
                    PerfYear = jb.PerfYear

                }).ToListAsync();
        }

        public async Task<YearsDto?> GetByIdAsync(int id)
        {
            var jt = await _context.Years
                .AsNoTracking()
                .FirstOrDefaultAsync(j => j.Id == id);

            if (jt == null)
            {
                return null;
            }

            return new YearsDto
            {
                YearDesc = jt.YearDesc,
                PerfYear = jt.PerfYear
            };
        }

        public async Task<(List<YearsDto> inserted, List<YearsDto> skipped)> CreateBulkAsync(List<YearsDto> dtos)
        {
            var inserted = new List<YearsDto>();
            var skipped = new List<YearsDto>();
            foreach (var dto in dtos)
            {
                // Check if record already exists
                var existing = await _context.Years
                    .FirstOrDefaultAsync(y => y.YearDesc == dto.YearDesc);

                if (existing != null)
                {
                    // Track skipped record
                    skipped.Add(new YearsDto
                    {
                        Id = existing.Id,
                        YearDesc = existing.YearDesc,
                        PerfYear = existing.PerfYear
                    });
                    continue;
                }

                var entity = new Year
                {
                    YearDesc = dto.YearDesc,
                    PerfYear = dto.PerfYear
                };

                _context.Years.Add(entity);
                await _context.SaveChangesAsync();

                inserted.Add(new YearsDto
                {
                    Id = entity.Id,
                    YearDesc = entity.YearDesc,
                    PerfYear = entity.PerfYear
                });
            }

            return (inserted, skipped);
        }


        public async Task<YearsDto?> UpdateAsync(int id, YearsDto dto)
        {
            var entity = await _context.Years.FindAsync(id);
            if (entity == null) return null;

            entity.YearDesc = dto.YearDesc;
            entity.PerfYear = dto.PerfYear;

            await _context.SaveChangesAsync();
            return dto;
        }
        public async Task<bool> DeleteAsync(int id)
        {
            var entity = await _context.Years.FindAsync(id);
            if (entity == null) return false;

            _context.Years.Remove(entity);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<YearsDto>> SearchAsync(string query)
        {
            if (string.IsNullOrWhiteSpace(query) || query.Length < 2)
            {
                return Enumerable.Empty<YearsDto>();
            }

            return await _context.Years
                .AsNoTracking()
                .Where(mj => EF.Functions.Like(mj.Id.ToString(), $"%{query}%")
                          || EF.Functions.Like(mj.YearDesc, $"%{query}%"))
                .OrderBy(mj => mj.Id)
                .Take(20)
                .Select(mj => new YearsDto
                {
                    Id = mj.Id,
                    YearDesc = mj.YearDesc
                })
                .ToListAsync();
        }


    }
}
