using ITAssetManager.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using ITAssetManager.Data.Repositories;
using ITAssetManager.Web.Infrastructure.Extensions;
using ITAssetManager.Data.Seeding;
using ITAssetManager.Data.Seeding.Contracts;
using Microsoft.AspNetCore.Mvc;

namespace ITAssetManager.Web
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);


            var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");


            builder.Services.AddDbContext<AssetManagerDbContext>(options =>
            {
                options.UseSqlServer(connectionString);
            });


            builder.Services.AddDatabaseDeveloperPageExceptionFilter();

            builder.Services.AddDefaultIdentity<IdentityUser>(options =>
            {
                builder.Configuration.GetSection("Identity").Bind(options);
            })
            .AddRoles<IdentityRole>()
            .AddEntityFrameworkStores<AssetManagerDbContext>();

            builder.Services.RegisterRepositories(typeof(AssetRepository));

            builder.Services.AddScoped<IIdentitySeeder, IdentitySeeder>();

            builder.Services.AddControllersWithViews(options =>
            {
                options.Filters.Add(new AutoValidateAntiforgeryTokenAttribute());
            });

            var app = builder.Build();


            if (app.Environment.IsDevelopment())
            {
                app.UseMigrationsEndPoint();
            }
            else
            {
                app.UseExceptionHandler("/Home/Error");
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();

            app.UseAuthentication();
            app.UseAuthorization();

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");
            app.MapRazorPages();

            await app.SeedIdentityAsync();

            await app.RunAsync();
        }
    }
}
