using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MSAD_API_Prototype.Migrations
{
    /// <inheritdoc />
    public partial class AddRevisions1FinalAdditions : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "UserID",
                table: "Users",
                newName: "UserId");

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "UserId", "Email", "Role" },
                values: new object[,]
                {
                    { new Guid("11111111-1111-1111-1111-111111111111"), "student@cit.edu", "Student" },
                    { new Guid("22222222-2222-2222-2222-222222222222"), "admin@cit.edu", "Admin" },
                    { new Guid("33333333-3333-3333-3333-333333333333"), "org@cit.edu", "StoreOwner" }
                });

            migrationBuilder.InsertData(
                table: "Shops",
                columns: new[] { "ShopId", "OwnerId", "ShopName", "Status" },
                values: new object[] { new Guid("44444444-4444-4444-4444-444444444444"), new Guid("33333333-3333-3333-3333-333333333333"), "Engineering Student Council", 1 });

            migrationBuilder.InsertData(
                table: "Listings",
                columns: new[] { "ListingId", "Category", "IsRentable", "Price", "SellerId", "ShopId", "StockQuantity", "Title" },
                values: new object[] { new Guid("55555555-5555-5555-5555-555555555555"), "Org merch", false, 380.00m, new Guid("33333333-3333-3333-3333-333333333333"), new Guid("44444444-4444-4444-4444-444444444444"), 60, "Engineering Generic Shirt" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Listings",
                keyColumn: "ListingId",
                keyValue: new Guid("55555555-5555-5555-5555-555555555555"));

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: new Guid("11111111-1111-1111-1111-111111111111"));

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: new Guid("22222222-2222-2222-2222-222222222222"));

            migrationBuilder.DeleteData(
                table: "Shops",
                keyColumn: "ShopId",
                keyValue: new Guid("44444444-4444-4444-4444-444444444444"));

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "UserId",
                keyValue: new Guid("33333333-3333-3333-3333-333333333333"));

            migrationBuilder.RenameColumn(
                name: "UserId",
                table: "Users",
                newName: "UserID");
        }
    }
}
