using ITAssetManager.Services.AutoMapping;
using ITAssetManager.Services.Models.Users;

namespace ITAssetManager.ViewModels.Admin.UserManagement
{
    public class UserIndexViewModel : IMapFrom<UserListDto>
    {
        public string Id { get; set; } = null!;

        public string Email { get; set; } = null!;

        public bool IsAdministrator { get; set; }

        public bool IsCurrentUser { get; set; }
    }
}
