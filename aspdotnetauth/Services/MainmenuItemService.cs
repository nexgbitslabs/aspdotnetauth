using aspdotnetauth.Data;
using aspdotnetauth.Entities;
using aspdotnetauth.Models;
using Microsoft.EntityFrameworkCore;

namespace aspdotnetauth.Services
{
    public class MainmenuItemService : IMainmenuItemService
    {
        private readonly UserDbContext _context;

        public MainmenuItemService(UserDbContext context)
        {
            _context = context;
        }
        public async Task<IEnumerable<MainmenuItemDto>> GetAllAsync()
        {
            return await _context.MainmenuItem
                 .Include(mmt => mmt.MainMenu)
                 .Select(mmdta => new MainmenuItemDto
                 {
                     Id = mmdta.Id,
                     SMenuSubDesc = mmdta.SMenuSubDesc,
                     SMenuSubDescFr = mmdta.SMenuSubDescFr,
                     UrlLink = mmdta.UrlLink,
                     MainMenuId = mmdta.MainMenuId,
                     MainMenu = mmdta.MainMenu,
                     Icon = mmdta.Icon
                     
                 }).ToListAsync();
        }
        public async Task<MainmenuItemDto> GetByIdAsync(int id)
        {
            //declare a variale to hold the search
            var mgetid = await _context.MainmenuItem
                .AsNoTracking()
                 .Include(mmid => mmid.MainMenu)
     
                .FirstOrDefaultAsync(gmid => gmid.Id == id);

            //check if the retrieve data is null
            if (mgetid == null) return null;

            //return list of records
            return new MainmenuItemDto
            {
                Id = mgetid.Id,
                SMenuSubDesc = mgetid.SMenuSubDesc,
                SMenuSubDescFr= mgetid.SMenuSubDescFr,
                UrlLink = mgetid.UrlLink,
                MainMenu = mgetid.MainMenu,
                Icon = mgetid.Icon
            };
        }

        public async Task<(List<MainmenuItemDto> inserted, List<MainmenuItemAddDto> skipped)> CreateBulkAsync(List<MainmenuItemAddDto> dtos)
        {
            var inserted = new List<MainmenuItemDto>();
            var skipped = new List<MainmenuItemAddDto>();

            foreach (var dto in dtos)
            {
                // Skip if AccNo already exists
                var existing = await _context.MainmenuItem
                    .AsNoTracking()
                    .FirstOrDefaultAsync(ca => ca.SMenuSubDesc == dto.SMenuSubDesc);

                if (existing != null)
                {
                    skipped.Add(dto);
                    continue;
                }

                // Insert using AddDto
                var entity = new MainmenuItem
                {
                    SMenuSubDesc = dto.SMenuSubDesc,
                    SMenuSubDescFr = dto.SMenuSubDescFr,
                    MainMenuId = dto.MainMenuId,
                    Icon = dto.Icon
                };

                _context.MainmenuItem.Add(entity);
                await _context.SaveChangesAsync();



                // Retrieve the inserted entity with MajorAccount navigation
                //var insertedEntity = await _context.ChartOfAccounts
                //    .Include(ca => ca.MajorAccount)
                //    .FirstAsync(ca => ca.Id == entity.Id);

                //inserted.Add(new ChartofAccountDto
                //{
                //    Id = insertedEntity.Id,
                //    AccNo = insertedEntity.AccNo,
                //    AccDesc = insertedEntity.AccDesc,
                //    MajorAccountId = insertedEntity.MajorAccountId,
                //    MajorAccount = insertedEntity.MajorAccount,
                //    AccOrder = insertedEntity.AccOrder
                //});
            }

            return (inserted, skipped);
        }


        public async Task<MainmenuItemDto?> UpdateAsync(int id, MainmenuItemAddDto dto)
        {
            var entity = await _context.MainmenuItem.FindAsync(id);
            if (entity == null) return null;

            // Update only editable fields
            entity.Id = dto.Id;
            entity.MainMenuId = dto.MainMenuId;
            entity.SMenuSubDesc = dto.SMenuSubDesc;
            entity.SMenuSubDescFr = dto.SMenuSubDescFr;
            entity.UrlLink = dto.UrlLink;
            entity.MainMenuId = dto.MainMenuId;
            entity.Icon = dto.Icon;

            await _context.SaveChangesAsync();

            // Load navigation properties for mapping
            await _context.Entry(entity).Reference(smu => smu.MainMenu).LoadAsync();

            // Map to RetrieveDto
            return new MainmenuItemDto
            {
                Id = entity.Id,
                MainMenuId = entity.MainMenuId,
                SMenuSubDesc= entity.SMenuSubDesc,
                SMenuSubDescFr= entity.SMenuSubDescFr,
                UrlLink = entity.UrlLink,
                MainMenu = entity.MainMenu,
                Icon = dto.Icon
            };
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var entity = await _context.MainmenuItem.FindAsync(id);

            if (entity == null) return false;

            _context.MainmenuItem.Remove(entity);
            await _context.SaveChangesAsync();
            return true;

        }

    
    }
}
