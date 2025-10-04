using aspdotnetauth.Data;
using aspdotnetauth.Entities;
using aspdotnetauth.Models;
using Microsoft.EntityFrameworkCore;

namespace aspdotnetauth.Services
{
    public class AccountOpsTypeService : IAccountOpsTypeService
    {
        private readonly UserDbContext _context;

        public AccountOpsTypeService(UserDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<AccountOpsTypeDto>> GetAllAsync()
        {
            return await _context.AccountTypes
                .AsNoTracking()
                .OrderBy(jb => jb.Id)
                .Select(jb => new AccountOpsTypeDto
                {
                    Id = jb.Id,
                    AcctTypeDesc = jb.AcctTypeDesc,
                    AcctTypeOrder = jb.AcctTypeOrder

                }).ToListAsync();
        }

        public async Task<AccountOpsTypeDto?> GetByIdAsync(int id)
        {
            var jt = await _context.AccountTypes
                .AsNoTracking()
                .FirstOrDefaultAsync(j => j.Id == id);

            if (jt == null)
            {
                return null;
            }

            return new AccountOpsTypeDto
            {
                Id = jt.Id,
                AcctTypeDesc = jt.AcctTypeDesc,
                AcctTypeOrder = jt.AcctTypeOrder
            };
        }
        public async Task<AccountOpsTypeDto> CreateAsync(AccountOpsTypeDto dto)
        {
            var entity = new AccountOpsType
            {
                AcctTypeDesc = dto.AcctTypeDesc,
                AcctTypeOrder = dto.AcctTypeOrder
            };

            _context.AccountTypes.Add(entity);
            await _context.SaveChangesAsync();

            return dto;
        }

        public async Task<AccountOpsTypeDto?> UpdateAsync(int id, AccountOpsTypeDto dto)
        {
            var entity = await _context.AccountTypes.FindAsync(id);
            if (entity == null) return null;

            entity.AcctTypeDesc = dto.AcctTypeDesc;
            entity.AcctTypeOrder = dto.AcctTypeOrder;

            await _context.SaveChangesAsync();
            return dto;
        }
        public async Task<bool> DeleteAsync(int id)
        {
            var entity = await _context.AccountTypes.FindAsync(id);
            if (entity == null) return false;

            _context.AccountTypes.Remove(entity);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
