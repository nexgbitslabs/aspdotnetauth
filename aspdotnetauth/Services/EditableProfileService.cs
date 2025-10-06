using aspdotnetauth.Data;
using aspdotnetauth.Entities;
using aspdotnetauth.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualBasic;

namespace aspdotnetauth.Services
{
    public class EditableProfileService : IEditableProfileService
    {
        private readonly UserDbContext _context;

        public object EditableProfiles { get; internal set; }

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
                    FirstName = ep.FirstName,
                    LastName = ep.LastName,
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

        public async Task<IEnumerable<EditableProfileRetrieveDto>> SearchAsync(string query)
        {
            if (string.IsNullOrWhiteSpace(query) || query.Length < 2)
            {
                return Enumerable.Empty<EditableProfileRetrieveDto>();
            }

            return await _context.EditableProfiles
                .AsNoTracking()
                .Where(u =>
                    EF.Functions.Like(u.FirstName, $"%{query}%") ||
                    EF.Functions.Like(u.LastName, $"%{query}%") ||
                    EF.Functions.Like(u.MemberId, $"%{query}%")
                )
                .OrderBy(u => u.Id)
                .Take(20)
                .Select(u => new EditableProfileRetrieveDto
                {
                    Id = u.Id,
                    FirstName = u.FirstName,
                    LastName = u.LastName,
                    MemberId = u.MemberId,
                    UserId = u.UserId
                })
                .ToListAsync();
        }

        public async Task<string> UploadProfileImageAsync(Guid userId, IFormFile file)
        {
            if (file == null || file.Length == 0)
                throw new ArgumentException("No file provided.");

            var profile = await _context.EditableProfiles.FirstOrDefaultAsync(p => p.UserId == userId);
            if (profile == null)
                throw new InvalidOperationException("Profile not found.");

            var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "profile-images");
            if (!Directory.Exists(uploadsFolder))
                Directory.CreateDirectory(uploadsFolder);

            var fileExt = Path.GetExtension(file.FileName);
            var fileName = $"{Guid.NewGuid()}{fileExt}";
            var filePath = Path.Combine(uploadsFolder, fileName);

            using var stream = new FileStream(filePath, FileMode.Create);
            await file.CopyToAsync(stream);

            profile.ProfileImg = $"/profile-images/{fileName}";
            profile.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return profile.ProfileImg;
        }



    }
}
