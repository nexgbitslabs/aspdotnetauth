using aspdotnetauth.Data;
using aspdotnetauth.Entities;
using aspdotnetauth.Models;
using Microsoft.EntityFrameworkCore;

namespace aspdotnetauth.Services
{
    public class MainMenuService : IMainMenuService
    {
        private readonly UserDbContext _context;

        public MainMenuService(UserDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<MainMenuDto>> GetAllAsync()
        {
            return await _context.MainMenu
                .AsNoTracking()
                .OrderBy(mm => mm.Id)
                .Select(mm => new MainMenuDto
                {
                    Id = mm.Id,
                    MenuDesc = mm.MenuDesc,
                    MenuDescFr = mm.MenuDescFr,
                    Icon  = mm.Icon

                }).ToListAsync();
        }

        public async Task<MainMenuDto?> GetByIdAsync(int id)
        {
            var mmbyid = await _context.MainMenu
                .AsNoTracking()
                .FirstOrDefaultAsync(mmbyid => mmbyid.Id == id);

            if (mmbyid == null)
            {
                return null;
            }

            return new MainMenuDto
            {
                Id =mmbyid.Id,
                MenuDesc = mmbyid.MenuDesc,
                MenuDescFr = mmbyid.MenuDescFr,
                Icon = mmbyid.Icon
            };
        }
        public async Task<(List<MainMenuDto> inserted, List<MainMenuDto> skipped)> CreateBulkAsync(List<MainMenuDto> dtos)
        {
            var inserted = new List<MainMenuDto>();
            var skipped = new List<MainMenuDto>();
            foreach (var dto in dtos)
            {
                // Check if record already exists
                var existing = await _context.MainMenu
                    .FirstOrDefaultAsync(y => y.MenuDesc == dto.MenuDesc);

                if (existing != null)
                {
                    // Track skipped record
                    skipped.Add(new MainMenuDto
                    {
                        Id = existing.Id,
                        MenuDesc = existing.MenuDesc,
                        Icon = existing.Icon,
                        MenuDescFr = existing.MenuDescFr
                    });
                    continue;
                }

                var entity = new MainMenu
                {
                    MenuDesc = dto.MenuDesc,
                    Icon = dto.Icon,
                    MenuDescFr = dto.MenuDescFr
                };

                _context.MainMenu.Add(entity);
                await _context.SaveChangesAsync();

                inserted.Add(new MainMenuDto
                {
                    Id = entity.Id,
                    MenuDesc = entity.MenuDesc,
                    Icon = entity.Icon,
                    MenuDescFr = entity.MenuDescFr
                });
            }

            return (inserted, skipped);
        }

        public async Task<MainMenuDto?> UpdateAsync(int id, MainMenuDto dto)
        {
            var entity = await _context.MainMenu.FindAsync(id);
            if (entity == null) return null;

            entity.MenuDesc = dto.MenuDesc;
            entity.MenuDescFr = dto.MenuDescFr;
            entity.Icon = dto.Icon;

            await _context.SaveChangesAsync();
            return dto;
        }
        public async Task<bool> DeleteAsync(int id)
        {
            var entity = await _context.MainMenu.FindAsync(id);
            if (entity == null) return false;

            _context.MainMenu.Remove(entity);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
