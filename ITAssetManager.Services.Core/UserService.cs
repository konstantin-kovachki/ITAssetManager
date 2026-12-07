using ITAssetManager.GCommon;
using ITAssetManager.GCommon.Exceptions;
using ITAssetManager.Services.Core.Contracts;
using ITAssetManager.Services.Models.Users;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace ITAssetManager.Services.Core
{
    public class UserService : IUserService
    {
        private readonly UserManager<IdentityUser> userManager;

        public UserService(UserManager<IdentityUser> userManager)
        {
            this.userManager = userManager;
        }

        public async Task<IEnumerable<UserListDto>> GetAllAsync()
        {
            List<IdentityUser> users = await this.userManager.Users
                .OrderBy(u => u.Email)
                .ToListAsync();
            IList<IdentityUser> admins = await this.userManager
                .GetUsersInRoleAsync(ApplicationConstants.AdministratorRoleName);
            var result = new List<UserListDto>();

            foreach (IdentityUser user in users)
            {
                result.Add(new UserListDto
                {
                    Id = user.Id,
                    Email = user.Email ?? user.UserName ?? string.Empty,
                    IsAdministrator = admins.Any(a => a.Id == user.Id),
                });
            }

            return result;
        }

        public async Task<UserListDto> ToggleAdministratorAsync(string userId, string currentUserId)
        {
            if (userId == currentUserId)
            {
                throw new BusinessRuleViolationException(OutputMessages.User.CannotChangeYourselfMessage);
            }

            IdentityUser? user = await this.userManager.FindByIdAsync(userId);

            if (user == null)
            {
                throw new EntityNotFoundException(OutputMessages.User.NotFoundMessage);
            }

            string roleName = ApplicationConstants.AdministratorRoleName;
            bool isAdmin = await this.userManager.IsInRoleAsync(user, roleName);

            IdentityResult result;

            if (isAdmin)
            {
                result = await this.userManager.RemoveFromRoleAsync(user, roleName);
            }
            else
            {
                result = await this.userManager.AddToRoleAsync(user, roleName);
            }

            if (!result.Succeeded)
            {
                throw new EntityPersistFailureException(OutputMessages.User.OperationFailedMessage);
            }

            return new UserListDto
            {
                Id = user.Id,
                Email = user.Email ?? string.Empty,
                IsAdministrator = !isAdmin,   // the opposite of before
            };
        }

        public async Task<string> DeleteAsync(string userId, string currentUserId)
        {
            if (userId == currentUserId)
            {
                throw new BusinessRuleViolationException(OutputMessages.User.CannotChangeYourselfMessage);
            }

            IdentityUser? user = await this.userManager.FindByIdAsync(userId);

            if (user == null)
            {
                throw new EntityNotFoundException(OutputMessages.User.NotFoundMessage);
            }

            IdentityResult result = await this.userManager.DeleteAsync(user);

            if (!result.Succeeded)
            {
                throw new EntityPersistFailureException(OutputMessages.User.OperationFailedMessage);
            }

            return user.Email ?? string.Empty;
        }
    }
}
