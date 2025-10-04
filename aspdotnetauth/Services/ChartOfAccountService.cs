using aspdotnetauth.Data;
using aspdotnetauth.Entities;
using aspdotnetauth.Models;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;

namespace aspdotnetauth.Services
{
    public class ChartOfAccountService : IChartOfAccountService
    {
        private readonly UserDbContext _context;

        public ChartOfAccountService(UserDbContext context)
        {
            _context = context;
        }
        public async Task<IEnumerable<ChartofAccountDto>> GetAllAsync()
        {
            return await _context.ChartOfAccounts
                 .Include(ma => ma.MajorAccount)
                 .Select(ma => new ChartofAccountDto
                 {
                    Id = ma.Id,
                    AccNo = ma.AccNo,
                    AccDesc = ma.AccDesc,
                    AccOrder = ma.AccOrder,
                    MajorAccountId = ma.MajorAccountId,
                    MajorAccount = ma.MajorAccount,
                 }).ToListAsync();
        }
        public async Task<ChartofAccountDto> GetByIdAsync(int id)
        {
            //declare a variale to hold the search
            var gma = await _context.ChartOfAccounts
                .AsNoTracking()
                .Include(gma => gma.MajorAccount)
                .FirstOrDefaultAsync(gma => gma.Id == id);

            //check if the retrieve data is null
            if (gma == null) return null;

            //return list of records
            return new ChartofAccountDto
            {
                Id = gma.Id,
                MajorAccountId = gma.MajorAccountId,
                AccDesc = gma.AccDesc,  
                AccOrder = gma.AccOrder,               
                MajorAccount = gma.MajorAccount
            };
        }
        public async Task<(List<ChartofAccountDto> inserted, List<ChartOfAccountAddDto> skipped)> CreateBulkAsync(List<ChartOfAccountAddDto> dtos)
        {
            var inserted = new List<ChartofAccountDto>();
            var skipped = new List<ChartOfAccountAddDto>();

            foreach (var dto in dtos)
            {
                // Skip if AccNo already exists
                var existing = await _context.ChartOfAccounts
                    .AsNoTracking()
                    .FirstOrDefaultAsync(ca => ca.AccNo == dto.AccNo);

                if (existing != null)
                {
                    skipped.Add(dto);
                    continue;
                }

                // Insert using AddDto
                var entity = new ChartOfAccount
                {
                    AccNo = dto.AccNo,
                    AccDesc = dto.AccDesc,
                    MajorAccountId = dto.MajorAccountId,
                    AccOrder = dto.AccOrder
                };

                _context.ChartOfAccounts.Add(entity);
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



        public async Task<ChartOfAccountAddDto?> UpdateAsync(int id, ChartOfAccountAddDto dto)
        {
            var entity = await _context.ChartOfAccounts.FindAsync(id);
            if (entity == null) return null;

            // Update only editable fields
            entity.Id = dto.Id;
            entity.AccNo = dto.AccNo;
            entity.AccDesc = dto.AccDesc;
            entity.AccOrder = dto.AccOrder;
   
            await _context.SaveChangesAsync();

            // Load navigation properties for mapping
            await _context.Entry(entity).Reference(cacc => cacc.MajorAccount).LoadAsync();

            // Map to RetrieveDto
            return new ChartOfAccountAddDto
            {
                Id = entity.Id,
                AccNo = entity.AccNo,
                AccDesc = entity.AccDesc,
                AccOrder = entity.AccOrder
            };
        }


        public async Task<bool> DeleteAsync(int id)
        {
            var entity = await _context.ChartOfAccounts.FindAsync(id);

            if (entity == null) return false;

            _context.ChartOfAccounts.Remove(entity);
            await _context.SaveChangesAsync();
            return true;

        }


    }
}
