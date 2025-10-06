using aspdotnetauth.Models;
using Microsoft.AspNetCore.Mvc;

namespace aspdotnetauth.Services
{
    public interface IEditableProfileService
    {
        Task<IEnumerable<EditableProfileRetrieveDto>> GetAllAsync();
        Task<EditableProfileRetrieveDto> GetByIdAsync(int id);
        Task<EditableProfileRetrieveDto?> UpdateAsync(int id, EditableProfileAddDto dto);
        Task<bool> DeleteAsync(int id);

        Task<IEnumerable<EditableProfileRetrieveDto>> SearchAsync(string query);
        Task<string> UploadProfileImageAsync(Guid userId, IFormFile file);
    }

}
