using ITAssetManager.DataModels;
using ITAssetManager.GCommon;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ITAssetManager.Data.Configurations
{
    using static ITAssetManager.GCommon.EntityConstants;
    public class AssetConfiguration : IEntityTypeConfiguration<Asset>
    {
        public void Configure(EntityTypeBuilder<Asset> entity)
        {
            entity
               .HasQueryFilter(a => a.IsDeleted == false);

            entity
                .Property(a => a.PurchasePrice)
                .HasPrecision(AssetPricePrecision, AssetPriceScale);

            entity
                .Property(a => a.PurchaseDate)
                .HasColumnType("date");

             //Store the enum as readable text instead of a number.
             //That way in SSMS reordering the enum later can't corrupt data.
             //MaxLength avoids nvarchar(max) for a short value 
            entity
                .Property(a => a.Status)
                .HasConversion<string>()
                .HasMaxLength(AssetStatusMaxLength);

            entity
                .HasIndex(a => a.SerialNumber)
                .IsUnique();

            // Restrict a category that still has assets can't be deleted.
            entity
                .HasOne(a => a.AssetCategory)
                .WithMany(c => c.Assets)
                .HasForeignKey(a => a.AssetCategoryId)
                .OnDelete(DeleteBehavior.Restrict);


            entity
                .HasOne(a => a.Department)
                .WithMany(d => d.Assets)
                .HasForeignKey(a => a.DepartmentId)
                .OnDelete(DeleteBehavior.Restrict);


            entity.HasData(
                new Asset { Id = 1, Name = "Dell Latitude 5540", SerialNumber = "DL5540-0001", Description = "15.6\" business laptop, Intel i5, 16 GB RAM.", PurchaseDate = new DateTime(2025, 3, 12), PurchasePrice = 1149.00m, Status = AssetStatus.InStorage, AssetCategoryId = 1, DepartmentId = 1 },
                new Asset { Id = 2, Name = "Dell Latitude 5540", SerialNumber = "DL5540-0002", Description = "15.6\" business laptop, Intel i5, 16 GB RAM.", PurchaseDate = new DateTime(2025, 3, 12), PurchasePrice = 1149.00m, Status = AssetStatus.InStorage, AssetCategoryId = 1, DepartmentId = 2 },
                new Asset { Id = 3, Name = "Lenovo ThinkPad T14", SerialNumber = "LT14-1001", Description = "14\" laptop, AMD Ryzen 7, 32 GB RAM.", PurchaseDate = new DateTime(2024, 11, 4), PurchasePrice = 1390.50m, Status = AssetStatus.UnderRepair, AssetCategoryId = 1, DepartmentId = 1 },
                new Asset { Id = 4, Name = "MacBook Air 13 M3", SerialNumber = "MBA13-2201", Description = "13\" laptop for design work.", PurchaseDate = new DateTime(2025, 6, 20), PurchasePrice = 1299.00m, Status = AssetStatus.InStorage, AssetCategoryId = 1, DepartmentId = 4 },
                new Asset { Id = 5, Name = "HP EliteDesk 800 G9", SerialNumber = "HPED-3301", Description = "Small form factor office PC.", PurchaseDate = new DateTime(2024, 2, 15), PurchasePrice = 899.99m, Status = AssetStatus.InStorage, AssetCategoryId = 2, DepartmentId = 2 },
                new Asset { Id = 6, Name = "HP EliteDesk 800 G9", SerialNumber = "HPED-3302", Description = "Small form factor office PC.", PurchaseDate = new DateTime(2024, 2, 15), PurchasePrice = 899.99m, Status = AssetStatus.Retired, AssetCategoryId = 2, DepartmentId = 3 },
                new Asset { Id = 7, Name = "Dell UltraSharp U2723QE", SerialNumber = "DU27-4401", Description = "27\" 4K USB-C monitor.", PurchaseDate = new DateTime(2025, 1, 8), PurchasePrice = 589.00m, Status = AssetStatus.InStorage, AssetCategoryId = 3, DepartmentId = 1 },
                new Asset { Id = 8, Name = "LG 24MP400", SerialNumber = "LG24-4402", Description = "24\" Full HD monitor.", PurchaseDate = new DateTime(2023, 9, 30), PurchasePrice = 129.90m, Status = AssetStatus.InStorage, AssetCategoryId = 3, DepartmentId = 3 },
                new Asset { Id = 9, Name = "Samsung Galaxy S24", SerialNumber = "SGS24-5501", Description = "Company smartphone, 256 GB.", PurchaseDate = new DateTime(2025, 4, 2), PurchasePrice = 849.00m, Status = AssetStatus.InStorage, AssetCategoryId = 4, DepartmentId = 4 },
                new Asset { Id = 10, Name = "iPhone 15", SerialNumber = "IP15-5502", Description = "Company smartphone, 128 GB.", PurchaseDate = new DateTime(2024, 10, 18), PurchasePrice = 929.00m, Status = AssetStatus.UnderRepair, AssetCategoryId = 4, DepartmentId = 2 },
                new Asset { Id = 11, Name = "Logitech MX Keys Combo", SerialNumber = "LMX-6601", Description = "Wireless keyboard and mouse set.", PurchaseDate = new DateTime(2025, 2, 25), PurchasePrice = 159.00m, Status = AssetStatus.InStorage, AssetCategoryId = 5, DepartmentId = 1 },
                new Asset { Id = 12, Name = "Brother HL-L2350DW", SerialNumber = "BRHL-6602", Description = "Monochrome laser printer.", PurchaseDate = new DateTime(2023, 5, 11), PurchasePrice = 179.00m, Status = AssetStatus.Retired, AssetCategoryId = 5, DepartmentId = 3 },
                new Asset { Id = 13, Name = "Jabra Evolve2 65", SerialNumber = "JE65-6603", Description = "Wireless headset for calls.", PurchaseDate = new DateTime(2025, 7, 7), PurchasePrice = 219.00m, Status = AssetStatus.InStorage, AssetCategoryId = 5, DepartmentId = 4 },
                new Asset { Id = 14, Name = "Lenovo ThinkPad T14", SerialNumber = "LT14-1002", Description = "14\" laptop, AMD Ryzen 7, 32 GB RAM.", PurchaseDate = new DateTime(2024, 11, 4), PurchasePrice = 1390.50m, Status = AssetStatus.InStorage, AssetCategoryId = 1, DepartmentId = 3 });
        }
    }
}
