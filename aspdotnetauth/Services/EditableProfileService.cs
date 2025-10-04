using aspdotnetauth.Data;
using aspdotnetauth.Entities;
using aspdotnetauth.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualBasic;

namespace aspdotnetauth.Services
{
    public class EditableProfileService : IEditableProfileService
    {
        private readonly UserDbContext _context;

        public EditableProfileService(UserDbContext context)
        {
            _context = context;
        }
        public async Task<IEnumerable<EditableProfileRetrieveDto>> GetAllAsync()
        {
            return await _context.EditableProfiles
                 .Include(ep => ep.User)
                 .Include(ep => ep.Title)
                 .Select(ep => new EditableProfileRetrieveDto
                 {
                    Id = ep.Id,
                    UserId = ep.UserId,
                    UserName = ep.User.Username,
                    Title = ep.Title.TitleDesc,
                    ProfileImg = ep.ProfileImg,
                    MemberId = ep.MemberId,
                    Dob = ep.Dob,
                    Residence = ep.Residence,
                    DateJoined = ep.DateJoined,
                    CreatedAt = ep.CreatedAt,
                    UpdatedAt = ep.UpdatedAt,
                    DeathDate = ep.DeathDate,
                    Gender = ep.Gender,
                    Status = ep.Status,
                    Bio = ep.Bio,
                 }).ToListAsync();
        }
        public async Task<EditableProfileRetrieveDto> GetByIdAsync(int id)
        {
            //declare a variale to hold the search
            var gpe = await _context.EditableProfiles
                .AsNoTracking()
                .Include(gpe => gpe.User)
                .Include(gpe => gpe.Title)
                .FirstOrDefaultAsync(pe => pe.Id == id);

            //check if the retrieve data is null
            if (gpe == null) return null;

            //return list of records
            return new EditableProfileRetrieveDto
            {
                Id = gpe.Id,
                UserId = gpe.UserId,
                UserName = gpe.User.Username,
                Title = gpe.Title.TitleDesc,
                ProfileImg = gpe.ProfileImg,
                MemberId = gpe.MemberId,
                Dob = gpe.Dob,
                Residence = gpe.Residence,
                DateJoined = gpe.DateJoined,
                CreatedAt = gpe.CreatedAt,
                UpdatedAt = gpe.UpdatedAt,
                DeathDate = gpe.DeathDate,
                Gender = gpe.Gender,
                Status = gpe.Status,
                Bio = gpe.Bio

            };
        }
  

        public async Task<EditableProfileRetrieveDto?> UpdateAsync(int id, EditableProfileAddDto dto)
        {
            var entity = await _context.EditableProfiles.FindAsync(id);
            if (entity == null) return null;

            // Update only editable fields
            entity.UserId = dto.UserId;
            entity.TitleId = dto.TitleId;
            entity.Dob = dto.Dob;
            entity.Residence = dto.Residence;
            entity.DateJoined = dto.DateJoined;
            entity.DeathDate = dto.DeathDate;
            entity.Gender = dto.Gender;
            entity.Status = dto.Status;
            entity.Bio = dto.Bio;
            entity.ProfileImg = dto.ProfileImg;
            entity.MemberId = dto.MemberId;

            // System-managed fields
            entity.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            // Load navigation properties for mapping
            await _context.Entry(entity).Reference(p => p.User).LoadAsync();
            await _context.Entry(entity).Reference(p => p.Title).LoadAsync();

            // Map to RetrieveDto
            return new EditableProfileRetrieveDto
            {
                Id = entity.Id,
                UserId = entity.UserId,
                UserName = entity.User.Username,
                TitleId = entity.TitleId,
                ProfileImg = entity.ProfileImg,
                MemberId = entity.MemberId,
                Dob = entity.Dob,
                Residence = entity.Residence,
                DateJoined = entity.DateJoined,
                CreatedAt = entity.CreatedAt,
                UpdatedAt = entity.UpdatedAt,
                DeathDate = entity.DeathDate,
                Gender = entity.Gender,
                Status = entity.Status,
                Bio = entity.Bio
            };
        }


        public async Task<bool> DeleteAsync(int id)
        {
            var entity = await _context.EditableProfiles.FindAsync(id);

            if (entity == null) return false;

            _context.EditableProfiles.Remove(entity);
            await _context.SaveChangesAsync();
            return true;

        }
    }
}
