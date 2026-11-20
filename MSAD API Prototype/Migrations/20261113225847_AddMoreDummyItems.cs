using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MSAD_API_Prototype.Migrations
{
    /// <inheritdoc />
    public partial class AddMoreDummyItems : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Listings",
                columns: new[] { "ListingId", "Category", "IsRentable", "Price", "SellerId", "ShopId", "StockQuantity", "Title" },
                values: new object[,]
                {
                    { new Guid("44444555-5555-5555-5555-555555555555"), "Apparel", false, 380.00m, new Guid("33333333-3333-3333-3333-333333333333"), new Guid("44444444-4444-4444-4444-444444444444"), 50, "Engineering Org Tee" },
                    { new Guid("66666666-6666-6666-6666-666666666666"), "Accessories", false, 150.00m, new Guid("33333333-3333-3333-3333-333333333333"), new Guid("44444444-4444-4444-4444-444444444444"), 100, "CIT-U Lanyard" },
                    { new Guid("77777777-7777-7777-7777-777777777777"), "School supplies", false, 500.00m, new Guid("33333333-3333-3333-3333-333333333333"), new Guid("44444444-4444-4444-4444-444444444444"), 2, "MSAD Textbook (Used)" },
                    { new Guid("88888888-8888-8888-8888-888888888888"), "Apparel", false, 1200.00m, new Guid("33333333-3333-3333-3333-333333333333"), new Guid("44444444-4444-4444-4444-444444444444"), 15, "Department Jacket" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Listings",
                keyColumn: "ListingId",
                keyValue: new Guid("44444555-5555-5555-5555-555555555555"));

            migrationBuilder.DeleteData(
                table: "Listings",
                keyColumn: "ListingId",
                keyValue: new Guid("66666666-6666-6666-6666-666666666666"));

            migrationBuilder.DeleteData(
                table: "Listings",
                keyColumn: "ListingId",
                keyValue: new Guid("77777777-7777-7777-7777-777777777777"));

            migrationBuilder.DeleteData(
                table: "Listings",
                keyColumn: "ListingId",
                keyValue: new Guid("88888888-8888-8888-8888-888888888888"));
        }
    }
}
