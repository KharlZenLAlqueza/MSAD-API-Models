using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MSAD_API_Prototype.Migrations
{
    /// <inheritdoc />
    public partial class SeedFirstYearListings : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Listings",
                columns: new[] { "ListingId", "Category", "IsRentable", "Price", "SellerId", "ShopId", "StockQuantity", "Title" },
                values: new object[,]
                {
                    { new Guid("99999999-9999-9999-9999-999999999991"), "PE gear", true, 50.00m, new Guid("11111111-1111-1111-1111-111111111111"), null, 3, "PE Yoga Mat (with Strap)" },
                    { new Guid("99999999-9999-9999-9999-999999999992"), "Lab gear", true, 45.00m, new Guid("11111111-1111-1111-1111-111111111111"), null, 4, "Chemistry Lab Gown (Medium)" },
                    { new Guid("99999999-9999-9999-9999-999999999993"), "Lab gear", false, 120.00m, new Guid("11111111-1111-1111-1111-111111111111"), null, 5, "Safety Lab Goggles (Anti-Fog)" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Listings",
                keyColumn: "ListingId",
                keyValue: new Guid("99999999-9999-9999-9999-999999999991"));

            migrationBuilder.DeleteData(
                table: "Listings",
                keyColumn: "ListingId",
                keyValue: new Guid("99999999-9999-9999-9999-999999999992"));

            migrationBuilder.DeleteData(
                table: "Listings",
                keyColumn: "ListingId",
                keyValue: new Guid("99999999-9999-9999-9999-999999999993"));
        }
    }
}
