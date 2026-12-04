using ITAssetManager.Data.Seeding.Contracts;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITAssetManager.Data.Seeding
{
    using static ITAssetManager.GCommon.ApplicationConstants;
    using static ITAssetManager.GCommon.ExceptionMessages;
    public class IdentitySeeder : IIdentitySeeder
    {
        private static readonly string[] Roles = { AdministratorRoleName, UserRoleName };

        private readonly RoleManager<IdentityRole> roleManager;
        private readonly UserManager<IdentityUser> userManager;

        public IdentitySeeder( 
            RoleManager<IdentityRole> roleManager, 
            UserManager<IdentityUser> userManager)
        {
            this.roleManager = roleManager;
            this.userManager = userManager;
        }

        public async Task SeedAdministratorAsync(string email, string password)
        {
            IdentityUser? admin = await this.userManager.FindByEmailAsync(email);

            if (admin == null)
            {
                admin = new IdentityUser
                {
                    UserName = email,
                    Email = email, 
                    EmailConfirmed = true,
                };

                IdentityResult createResult = await this.userManager.CreateAsync(admin, password);

                if (!createResult.Succeeded)
                {
                    throw new InvalidOperationException(AdminSeedingFailedMessage);
                }
            }

            if (!await this.userManager.IsInRoleAsync(admin, AdministratorRoleName))
            {
                IdentityResult roleResult = await this.userManager
                    .AddToRoleAsync(admin, AdministratorRoleName);

                if (!roleResult.Succeeded)
                {
                    throw new InvalidOperationException(AdminSeedingFailedMessage);
                }
            }
        }

        public async Task SeedRolesAsync()
        {
            foreach (string roleName in Roles)
            {

                if (await this.roleManager.RoleExistsAsync(roleName))
                {
                    continue;
                }

                IdentityResult result = await this.roleManager
                    .CreateAsync(new IdentityRole(roleName));

                if (!result.Succeeded)
                {
                    throw new InvalidOperationException(string.Format(RoleSeedingFailedMessage, roleName));
                }
            }
        }
    }
}
