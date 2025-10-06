using aspdotnetauth.Data;
using aspdotnetauth.Entities;
using aspdotnetauth.Models;
using Microsoft.EntityFrameworkCore;

namespace aspdotnetauth.Services
{
    public class MajorAccountService : IMajorAccountService
    {
        private readonly UserDbContext _context;

        public MajorAccountService(UserDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<MajorAccountDto>> GetAllAsync()
        {
            return await _context.MajorAccounts
                .AsNoTracking()
                .OrderBy(mjacc => mjacc.Id)
                .Select(mjacc => new MajorAccountDto
                {
                    Id = mjacc.Id,
                    MacChdNo = mjacc.MacChdNo,
                    MacChdDesc = mjacc.MacChdDesc,
                    MacCOrder = mjacc.MacCOrder

                }).ToListAsync();
        }

        public async Task<MajorAccountDto?> GetByIdAsync(int id)
        {
            var mjget = await _context.MajorAccounts
                .AsNoTracking()
                .FirstOrDefaultAsync(mj => mj.Id == id);

            if (mjget == null)
            {
                return null;
            }

            return new MajorAccountDto
            {
                Id = mjget.Id,
                MacChdNo = mjget.MacChdNo,
                MacChdDesc= mjget.MacChdDesc,
                MacCOrder= mjget.MacCOrder
            };
        }
        public async Task<(List<MajorAccountDto> inserted, List<MajorAccountDto> skipped)> CreateBulkAsync(List<MajorAccountDto> dtos)
        {
            var inserted = new List<MajorAccountDto>();
            var skipped = new List<MajorAccountDto>();
            foreach (var dto in dtos)
            {
                // Check if record already exists
                var existing = await _context.MajorAccounts
                    .FirstOrDefaultAsync(y => y.MacChdNo == dto.MacChdNo);

                if (existing != null)
                {
                    // Track skipped record
                    skipped.Add(new MajorAccountDto
                    {
                        Id = existing.Id,
                        MacChdNo = existing.MacChdNo,
                        MacChdDesc = existing.MacChdDesc
                       
                    });
                    continue;
                }

                var entity = new MajorAccount
                {
                    MacChdNo = dto.MacChdNo,
                    MacChdDesc = dto.MacChdDesc,
                    MacCOrder = dto.MacCOrder
                };

                _context.MajorAccounts.Add(entity);
                await _context.SaveChangesAsync();

                inserted.Add(new MajorAccountDto
                {
                    Id = entity.Id,
                    MacChdNo = entity.MacChdNo,
                    MacChdDesc= entity.MacChdDesc,
                    MacCOrder= entity.MacCOrder
                });
            }

            return (inserted, skipped);
        }

        public async Task<MajorAccountDto?> UpdateAsync(int id, MajorAccountDto dto)
        {
            var entity = await _context.MajorAccounts.FindAsync(id);
            if (entity == null) return null;

            entity.MacChdNo = dto.MacChdNo;
            entity.MacChdDesc = dto.MacChdDesc;
            entity.MacCOrder = dto.MacCOrder;

            await _context.SaveChangesAsync();
            return dto;
        }
        public async Task<bool> DeleteAsync(int id)
        {
            var entity = await _context.MajorAccounts.FindAsync(id);
            if (entity == null) return false    ;   

            _context.MajorAccounts.Remove(entity);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<MajorAccountDto>> SearchAsync(string query)
        {
            if (string.IsNullOrWhiteSpace(query) || query.Length < 2)
            {
                return Enumerable.Empty<MajorAccountDto>();
            }

            return await _context.MajorAccounts
                .AsNoTracking()
                .Where(mj => EF.Functions.Like(mj.MacChdDesc, $"%{query}%")
                          || EF.Functions.Like(mj.MacChdNo.ToString(), $"%{query}%"))
                .OrderBy(mj => mj.Id)
                .Take(20)
                .Select(mj => new MajorAccountDto
                {
                    Id = mj.Id,
                    MacChdNo = mj.MacChdNo,
                    MacChdDesc = mj.MacChdDesc,
                    MacCOrder = mj.MacCOrder
                })
                .ToListAsync();
        }


    }
}
