using ITAssetManager.Services.Models.Users;

namespace ITAssetManager.Services.Core.Contracts
{
    public interface IUserService
    {
        Task<IEnumerable<UserListDto>> GetAllAsync();
        Task<UserListDto> ToggleAdministratorAsync(string userId, string currentUserId);
        Task<string> DeleteAsync(string userId, string currentUserId);
    }
}
