using ITAssetManager.DataModels;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;

namespace ITAssetManager.Data
{
    public class AssetManagerDbContext : IdentityDbContext<IdentityUser>
    {
        public AssetManagerDbContext(DbContextOptions<AssetManagerDbContext> options)
            :base(options)
        {
            
        }

        public DbSet<Asset> Assets { get; set; } = null!;

        public DbSet<AssetCategory> AssetCategories { get; set; } = null!;

        public DbSet<Department> Departments { get; set; } = null!;

        public DbSet<Employee> Employees { get; set; } = null!;

        public DbSet<AssetAssignment> AssetAssignments { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.ApplyConfigurationsFromAssembly(typeof(AssetManagerDbContext).Assembly);
        }
    }
}
