using aspdotnetauth.Data;
using aspdotnetauth.Entities;
using aspdotnetauth.Models;
using Microsoft.EntityFrameworkCore;

namespace aspdotnetauth.Services
{
    public class GeneralLedgerService : IGeneralLedgerService
    {
        private readonly UserDbContext _context;

        public GeneralLedgerService(UserDbContext context)
        {
            _context = context;
        }
        public async Task<IEnumerable<GeneralLedgerDto>> GetAllAsync()
        {
            return await _context.GeneralLedgers
                 .Include(gl => gl.User)
                 .Include(actype => actype.GlAccOpsType)
                 .Include(st => st.UserStaff)
                 .Include(glmem => glmem.UserMember)
                 .Include(prj => prj.ProjectCodes)
                 .Select(gldta => new GeneralLedgerDto
                 {
                     Id = gldta.Id,
                     UserId = gldta.User.Id,
                     User = gldta.User,
                     TransactionId = gldta.TransactionId,
                     GlTransDesc = gldta.GlTransDesc,
                     GlAccOpsType = gldta.GlAccOpsType,
                     GlTransDate = gldta.GlTransDate,
                     GlPostingDate = gldta.GlPostingDate,
                     GlDebitAmt = gldta.GlDebitAmt,
                     GlCreditAmt = gldta.GlCreditAmt,
                     GlBalance = gldta.GlBalance,
                     GlFiscalYear = gldta.GlFiscalYear,
                     ProjectCodes = gldta.ProjectCodes,
                     GlTimestamp = gldta.GlTimestamp
                 }).ToListAsync();
        }
        public async Task<GeneralLedgerDto> GetByIdAsync(int id)
        {
            //declare a variale to hold the search
            var gglid = await _context.GeneralLedgers
                .AsNoTracking()
                 .Include(glid => glid.User)
                 .Include(actypeid => actypeid.GlAccOpsType)
                 .Include(stid => stid.UserStaff)
                 .Include(glmemid => glmemid.UserMember)
                 .Include(prjid => prjid.ProjectCodes)
                .FirstOrDefaultAsync(peid => peid.Id == id);

            //check if the retrieve data is null
            if (gglid == null) return null;

            //return list of records
            return new GeneralLedgerDto
            {
                Id = gglid.Id,
                UserId = gglid.User.Id,
                User = gglid.User,
                TransactionId = gglid.TransactionId,
                GlTransDesc = gglid.GlTransDesc,
                GlAccOpsType = gglid.GlAccOpsType,
                GlTransDate = gglid.GlTransDate,
                GlPostingDate = gglid.GlPostingDate,
                GlDebitAmt = gglid.GlDebitAmt,
                GlCreditAmt = gglid.GlCreditAmt,
                GlBalance = gglid.GlBalance,
                GlFiscalYear = gglid.GlFiscalYear,
                ProjectCodes = gglid.ProjectCodes,
                GlTimestamp = gglid.GlTimestamp

            };
        }
       
        public async Task<GeneralLedgerDto> CreateAsync(GeneralLedgerDto dto)
        {
            // Map DTO to entity
            var entity = new GeneralLedger
            {
                TransactionId = dto.TransactionId,
                GlTransDesc = dto.GlTransDesc,
                UserId = dto.UserId,
                OpTypeId = dto.OpTypeId,
                GlTransDate = dto.GlTransDate,
                GlStaffId = dto.GlStaffId,
                GlMember = dto.GlMember,
                GlPostingDate = dto.GlPostingDate,
                GlDebitAmt = dto.GlDebitAmt,
                GlCreditAmt = dto.GlCreditAmt,
                GlBalance = dto.GlBalance,
                GlFiscalYear = dto.GlFiscalYear,
                GlProjectCode = dto.GlProjectCode,
                GlTimestamp = dto.GlTimestamp
            };

            // Add and save
            _context.GeneralLedgers.Add(entity);
            await _context.SaveChangesAsync();

            // Load navigation properties for mapping
            await _context.Entry(entity).Reference(ru => ru.User).LoadAsync();
            await _context.Entry(entity).Reference(ractype => ractype.GlAccOpsType).LoadAsync();
            await _context.Entry(entity).Reference(rstaff => rstaff.UserStaff).LoadAsync();
            await _context.Entry(entity).Reference(rmem => rmem.UserMember).LoadAsync();
            await _context.Entry(entity).Reference(rpj => rpj.ProjectCodes).LoadAsync();

            // Map back to DTO
            return new GeneralLedgerDto
            {
                Id = entity.Id,
                TransactionId = entity.TransactionId,
                GlTransDesc = entity.GlTransDesc,
                UserId = entity.UserId,
                User = entity.User,
                OpTypeId = entity.OpTypeId,
                GlAccOpsType = entity.GlAccOpsType,
                GlTransDate = entity.GlTransDate,
                GlStaffId = entity.GlStaffId,
                UserStaff = entity.UserStaff,
                GlMember = entity.GlMember,
                UserMember = entity.UserMember,
                GlPostingDate = entity.GlPostingDate,
                GlDebitAmt = entity.GlDebitAmt,
                GlCreditAmt = entity.GlCreditAmt,
                GlBalance = entity.GlBalance,
                GlFiscalYear = entity.GlFiscalYear,
                GlProjectCode = entity.GlProjectCode,
                ProjectCodes = entity.ProjectCodes,
                GlTimestamp = entity.GlTimestamp
            };
        }


        public async Task<GeneralLedgerDto?> UpdateAsync(int id, GeneralLedgerDto dto)
        {
            var entity = await _context.GeneralLedgers.FindAsync(id);
            if (entity == null) return null;

            // Update only editable fields
            entity.Id = dto.Id;
            entity.TransactionId = dto.TransactionId;
            entity.GlTransDesc = dto.GlTransDesc;
            entity.UserId = dto.UserId;
            entity.OpTypeId = dto.OpTypeId;
            entity.GlTransDate = dto.GlTransDate;
            entity.GlStaffId = dto.GlStaffId;
            entity.GlMember = dto.GlMember;
            entity.GlPostingDate = dto.GlPostingDate;
            entity.GlDebitAmt = dto.GlDebitAmt;
            entity.GlCreditAmt = dto.GlCreditAmt;
            entity.GlBalance = dto.GlBalance;
            entity.GlFiscalYear = dto.GlFiscalYear;
            entity.ProjectCodes = dto.ProjectCodes;
            entity.GlTimestamp = dto.GlTimestamp;


            await _context.SaveChangesAsync();

            // Load navigation properties for mapping
            await _context.Entry(entity).Reference(ru => ru.User).LoadAsync();
            await _context.Entry(entity).Reference(ractype => ractype.GlAccOpsType).LoadAsync();
            await _context.Entry(entity).Reference(rstaff => rstaff.UserStaff).LoadAsync();
            await _context.Entry(entity).Reference(rmem => rmem.UserMember).LoadAsync();
            await _context.Entry(entity).Reference(rpj => rpj.ProjectCodes).LoadAsync();

            // Map to RetrieveDto
            return new GeneralLedgerDto
            {
                Id = entity.Id,
                TransactionId = entity.TransactionId,
                GlTransDesc = entity.GlTransDesc,
                UserId = entity.UserId,
                User = entity.User,
                OpTypeId = entity.OpTypeId,
                GlAccOpsType = entity.GlAccOpsType,
                GlTransDate = entity.GlTransDate,
                GlStaffId = entity.GlStaffId,
                UserStaff = entity.UserStaff,
                GlMember = entity.GlMember,
                UserMember = entity.UserMember,
                GlPostingDate = entity.GlPostingDate,
                GlDebitAmt = entity.GlDebitAmt,
                GlCreditAmt = entity.GlCreditAmt,
                GlBalance = entity.GlBalance,
                GlFiscalYear = entity.GlFiscalYear,
                GlProjectCode = entity.GlProjectCode,
                ProjectCodes = entity.ProjectCodes,
                GlTimestamp = entity.GlTimestamp
            };
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var entity = await _context.GeneralLedgers.FindAsync(id);

            if (entity == null) return false;

            _context.GeneralLedgers.Remove(entity);
            await _context.SaveChangesAsync();
            return true;

        }
    }

        
}
