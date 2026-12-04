using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using ITAssetManager.Data.Seeding.Contracts;


namespace ITAssetManager.Web.Infrastructure.Extensions
{
    using static ITAssetManager.GCommon.ExceptionMessages;
    public static class WebApplicationExtensions
    {
        public static async Task SeedIdentityAsync(this WebApplication app)
        {

            using IServiceScope scope = app.Services.CreateScope();

            IIdentitySeeder seeder = scope.ServiceProvider
                .GetRequiredService<IIdentitySeeder>();


            string? adminEmail = app.Configuration["UserSeed:AdminEmail"];
            string? adminPassword = app.Configuration["UserSeed:AdminPassword"];

            if (string.IsNullOrWhiteSpace(adminEmail))
            {
                throw new InvalidOperationException(AdminEmailMissingMessage);
            }

            if (string.IsNullOrWhiteSpace(adminPassword))
            {
                throw new InvalidOperationException(AdminPasswordMissingMessage);
            }

            await seeder.SeedRolesAsync(); 
            await seeder.SeedAdministratorAsync(adminEmail, adminPassword);
        }
    }
}
