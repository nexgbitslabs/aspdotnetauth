using aspdotnetauth.Data;
using aspdotnetauth.Entities;
using aspdotnetauth.Models;
using Microsoft.EntityFrameworkCore;

namespace aspdotnetauth.Services
{
    public class TransTypeService : ITransTypeService
    {
        private readonly UserDbContext _context;

        public TransTypeService(UserDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<TransTypeDto>> GetAllAsync()
        {
            return await _context.TransTypes
                .AsNoTracking()
                .OrderBy(jb => jb.Id)
                .Select(jb => new TransTypeDto
                {
                    Id = jb.Id,
                    TranTypeDesc = jb.TranTypeDesc,

                }).ToListAsync();
        }

        public async Task<TransTypeDto?> GetByIdAsync(int id)
        {
            var jt = await _context.TransTypes
                .AsNoTracking()
                .FirstOrDefaultAsync(j => j.Id == id);

            if (jt == null)
            {
                return null;
            }

            return new TransTypeDto
            {
                Id=jt.Id,
                TranTypeDesc=jt.TranTypeDesc,
            };
        }
        public async Task<(List<TransTypeDto> inserted, List<TransTypeDto> skipped)> CreateBulkAsync(List<TransTypeDto> dtos)
        {
            var inserted = new List<TransTypeDto>();
            var skipped = new List<TransTypeDto>();
            foreach (var dto in dtos)
            {
                // Check if record already exists
                var existing = await _context.TransTypes
                    .FirstOrDefaultAsync(y => y.TranTypeDesc == dto.TranTypeDesc);

                if (existing != null)
                {
                    // Track skipped record
                    skipped.Add(new TransTypeDto
                    {
                        Id = existing.Id,
                        TranTypeDesc = existing.TranTypeDesc
                    });
                    continue;
                }

                var entity = new TransType
                {
                    Id  = dto.Id,
                    TranTypeDesc = dto.TranTypeDesc
                };

                _context.TransTypes.Add(entity);
                await _context.SaveChangesAsync();

                inserted.Add(new TransTypeDto
                {   Id =entity.Id,
                    TranTypeDesc = entity.TranTypeDesc
                });
            }

            return (inserted, skipped);
        }

        public async Task<TransTypeDto?> UpdateAsync(int id, TransTypeDto dto)
        {
            var entity = await _context.TransTypes.FindAsync(id);
            if (entity == null) return null;

            entity.TranTypeDesc = dto.TranTypeDesc;

            await _context.SaveChangesAsync();
            return dto;
        }
        public async Task<bool> DeleteAsync(int id)
        {
            var entity = await _context.TransTypes.FindAsync(id);
            if (entity == null) return false;

            _context.TransTypes.Remove(entity);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<TransTypeDto>> SearchAsync(string query)
        {
            if (string.IsNullOrWhiteSpace(query) || query.Length < 2)
            {
                return Enumerable.Empty<TransTypeDto>();
            }

            return await _context.TransTypes
                .AsNoTracking()
                .Where(mj => EF.Functions.Like(mj.Id.ToString(), $"%{query}%")
                          || EF.Functions.Like(mj.TranTypeDesc, $"%{query}%"))
                .OrderBy(mj => mj.Id)
                .Take(20)
                .Select(mj => new TransTypeDto
                {
                    Id = mj.Id,
                    TranTypeDesc = mj.TranTypeDesc
                })
                .ToListAsync();
        }
    }
}
