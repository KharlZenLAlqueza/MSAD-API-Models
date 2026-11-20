using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MSAD_API_Prototype.Migrations
{
    /// <inheritdoc />
    public partial class AddListingStock : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "StockQuantity",
                table: "Listings",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "StockQuantity",
                table: "Listings");
        }
    }
}
