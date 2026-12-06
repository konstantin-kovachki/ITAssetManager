using ITAssetManager.Services.AutoMapping;
using Microsoft.AspNetCore.Identity;


namespace ITAssetManager.Services.Models.Common
{
    public class UserLookupDto : IMapFrom<IdentityUser>
    {
        public string Id { get; set; } = null!;

        public string? Email { get; set; }
    }
}
