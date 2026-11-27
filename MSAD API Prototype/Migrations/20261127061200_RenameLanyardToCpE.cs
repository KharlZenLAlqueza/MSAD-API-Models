using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MSAD_API_Prototype.Migrations
{
    /// <inheritdoc />
    public partial class RenameLanyardToCpE : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Listings",
                keyColumn: "ListingId",
                keyValue: new Guid("66666666-6666-6666-6666-666666666666"),
                column: "Title",
                value: "CpE Department Lanyard");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Listings",
                keyColumn: "ListingId",
                keyValue: new Guid("66666666-6666-6666-6666-666666666666"),
                column: "Title",
                value: "CIT-U Lanyard");
        }
    }
}
