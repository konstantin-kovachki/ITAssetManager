using ITAssetManager.Data;
using ITAssetManager.Data.Repositories;
using ITAssetManager.Data.Seeding;
using ITAssetManager.Data.Seeding.Contracts;
using ITAssetManager.Services.AutoMapping;
using ITAssetManager.Services.Core;
using ITAssetManager.Services.Models.Assets;
using ITAssetManager.ViewModels.Assets;
using ITAssetManager.Web.Infrastructure.Extensions;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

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
            builder.Services.RegisterApplicationServices(typeof(AssetService));
            AutoMapperConfig.RegisterMappings(
                typeof(AssetAllDto).Assembly,
                typeof(AssetIndexViewModel).Assembly);
            builder.Services.AddSingleton(AutoMapperConfig.MapperInstance);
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

            app.UseStatusCodePagesWithReExecute("/Home/HttpError", "?code={0}");

            app.UseRequestLocalization(options =>
            {
                options.SetDefaultCulture("en-US");
                options.AddSupportedCultures("en-US");
                options.AddSupportedUICultures("en-US");
            });

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();

            app.UseAuthentication();
            app.UseAuthorization();
            app.MapControllerRoute(
                name: "areas",
                pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}");

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");
            app.MapRazorPages();
            await app.SeedIdentityAsync();

            await app.RunAsync();
        }
    }
}
