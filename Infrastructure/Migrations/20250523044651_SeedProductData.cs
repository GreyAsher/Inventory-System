using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class SeedProductData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "ProductID", "CategoryID", "DateAdded", "DateUpdated", "OriginalPrice", "ProductImage", "ProductName", "Quantity", "RetailPrice", "StockQuantity" },
                values: new object[] { 1, null, new DateTime(2025, 5, 23, 12, 46, 50, 392, DateTimeKind.Local).AddTicks(7811), new DateTime(2025, 5, 23, 12, 46, 50, 392, DateTimeKind.Local).AddTicks(8073), 10.00m, null, "Sample Product", 0, 15.00m, 100 });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductID",
                keyValue: 1);
        }
    }
}
