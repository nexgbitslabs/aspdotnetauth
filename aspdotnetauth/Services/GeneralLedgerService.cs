using aspdotnetauth.Data;
using aspdotnetauth.Entities;
using aspdotnetauth.Models;
using Microsoft.AspNetCore.Mvc;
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


        private async Task RecalculateBalancesForMemberAsync(Guid memberId)
        {
            var ledgers = await _context.GeneralLedgers
                .Where(x => x.GlMember == memberId)
                .OrderBy(x => x.GlPostingDate)
                .ThenBy(x => x.Id)
                .ToListAsync();

            decimal runningBalance = 0;

            foreach (var ledger in ledgers)
            {
                if (ledger.OpTypeId == /* Credit Id */ 1)
                {
                    runningBalance += ledger.GlCreditAmt;
                }
                else if (ledger.OpTypeId == /* Debit Id */ 2)
                {
                    runningBalance -= ledger.GlDebitAmt;
                }

                ledger.GlBalance = runningBalance;
            }

            await _context.SaveChangesAsync();
        }

        public async Task<BulkInsertSummaryDto> CreateBulkAsync(List<GeneralLedgerAddDto> dtos)
        {
            if (dtos == null || !dtos.Any())
                return new BulkInsertSummaryDto
                {
                    Message = "No records provided.",
                    InsertedCount = 0,
                    AffectedMembers = new List<MemberSummaryDto>()
                };

            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                var affectedMembers = new HashSet<Guid>();
                var memberInsertCounts = new Dictionary<Guid, int>();

                foreach (var dto in dtos)
                {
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
                        GlFiscalYear = dto.GlFiscalYear,
                        GlProjectCode = dto.GlProjectCode,
                        GlTimestamp = dto.GlTimestamp
                    };

                    _context.GeneralLedgers.Add(entity);

                    affectedMembers.Add(dto.GlMember);

                    if (memberInsertCounts.ContainsKey(dto.GlMember))
                        memberInsertCounts[dto.GlMember]++;
                    else
                        memberInsertCounts[dto.GlMember] = 1;
                }

                await _context.SaveChangesAsync();

                // Recalculate balances for all affected members
                foreach (var memberId in affectedMembers)
                {
                    await RecalculateBalancesForMemberAsync(memberId);
                }

                await transaction.CommitAsync();

                // ✅ Build a summary report for return
                var memberSummaries = memberInsertCounts.Select(x => new MemberSummaryDto
                {
                    MemberId = x.Key,
                    InsertedCount = x.Value
                }).ToList();

                return new BulkInsertSummaryDto
                {
                    Message = $"Successfully inserted {dtos.Count} records across {affectedMembers.Count} member(s).",
                    InsertedCount = dtos.Count,
                    AffectedMembers = memberSummaries
                };
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return new BulkInsertSummaryDto
                {
                    Message = $"Bulk insert failed: {ex.Message}",
                    InsertedCount = 0,
                    AffectedMembers = new List<MemberSummaryDto>()
                };
            }
        }



        public async Task<string> UpdateAsync(int id, GeneralLedgerAddDto dto)
        {
            // Start a transaction
            await using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                var entity = await _context.GeneralLedgers.FindAsync(id);
                if (entity == null)
                    return "Record not found";

                // Update only editable fields (do not update Id)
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
                entity.GlProjectCode = dto.GlProjectCode;
                entity.GlTimestamp = dto.GlTimestamp;

                await _context.SaveChangesAsync();

                // Commit transaction if everything succeeded
                await transaction.CommitAsync();

                return "Updated successfully";
            }
            catch (Exception ex)
            {
                // Roll back if *anything* fails
                await transaction.RollbackAsync();

                // Optionally log the exception here (e.g., _logger.LogError(ex, ...))
                return $"Update failed: {ex.Message}";
            }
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
