using aspdotnetauth.Models;

namespace aspdotnetauth.Services
{
    public interface IEditableProfileService
    {
        Task<IEnumerable<EditableProfileRetrieveDto>> GetAllAsync();
        Task<EditableProfileRetrieveDto> GetByIdAsync(int id);
        Task<EditableProfileRetrieveDto?> UpdateAsync(int id, EditableProfileAddDto dto);
        Task<bool> DeleteAsync(int id);
    }

}
