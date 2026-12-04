using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace ITAssetManager.Data.Migrations
{
    /// <inheritdoc />
    public partial class SeedAssets : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Assets",
                columns: new[] { "Id", "AssetCategoryId", "DepartmentId", "Description", "IsDeleted", "Name", "PurchaseDate", "PurchasePrice", "SerialNumber", "Status" },
                values: new object[,]
                {
                    { 1, 1, 1, "15.6\" business laptop, Intel i5, 16 GB RAM.", false, "Dell Latitude 5540", new DateTime(2025, 3, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), 1149.00m, "DL5540-0001", "InStorage" },
                    { 2, 1, 2, "15.6\" business laptop, Intel i5, 16 GB RAM.", false, "Dell Latitude 5540", new DateTime(2025, 3, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), 1149.00m, "DL5540-0002", "InStorage" },
                    { 3, 1, 1, "14\" laptop, AMD Ryzen 7, 32 GB RAM.", false, "Lenovo ThinkPad T14", new DateTime(2024, 11, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), 1390.50m, "LT14-1001", "UnderRepair" },
                    { 4, 1, 4, "13\" laptop for design work.", false, "MacBook Air 13 M3", new DateTime(2025, 6, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), 1299.00m, "MBA13-2201", "InStorage" },
                    { 5, 2, 2, "Small form factor office PC.", false, "HP EliteDesk 800 G9", new DateTime(2024, 2, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), 899.99m, "HPED-3301", "InStorage" },
                    { 6, 2, 3, "Small form factor office PC.", false, "HP EliteDesk 800 G9", new DateTime(2024, 2, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), 899.99m, "HPED-3302", "Retired" },
                    { 7, 3, 1, "27\" 4K USB-C monitor.", false, "Dell UltraSharp U2723QE", new DateTime(2025, 1, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), 589.00m, "DU27-4401", "InStorage" },
                    { 8, 3, 3, "24\" Full HD monitor.", false, "LG 24MP400", new DateTime(2023, 9, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), 129.90m, "LG24-4402", "InStorage" },
                    { 9, 4, 4, "Company smartphone, 256 GB.", false, "Samsung Galaxy S24", new DateTime(2025, 4, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), 849.00m, "SGS24-5501", "InStorage" },
                    { 10, 4, 2, "Company smartphone, 128 GB.", false, "iPhone 15", new DateTime(2024, 10, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), 929.00m, "IP15-5502", "UnderRepair" },
                    { 11, 5, 1, "Wireless keyboard and mouse set.", false, "Logitech MX Keys Combo", new DateTime(2025, 2, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), 159.00m, "LMX-6601", "InStorage" },
                    { 12, 5, 3, "Monochrome laser printer.", false, "Brother HL-L2350DW", new DateTime(2023, 5, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), 179.00m, "BRHL-6602", "Retired" },
                    { 13, 5, 4, "Wireless headset for calls.", false, "Jabra Evolve2 65", new DateTime(2025, 7, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), 219.00m, "JE65-6603", "InStorage" },
                    { 14, 1, 3, "14\" laptop, AMD Ryzen 7, 32 GB RAM.", false, "Lenovo ThinkPad T14", new DateTime(2024, 11, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), 1390.50m, "LT14-1002", "InStorage" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Assets",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Assets",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Assets",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Assets",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Assets",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Assets",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Assets",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Assets",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Assets",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Assets",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Assets",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Assets",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Assets",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Assets",
                keyColumn: "Id",
                keyValue: 14);
        }
    }
}
