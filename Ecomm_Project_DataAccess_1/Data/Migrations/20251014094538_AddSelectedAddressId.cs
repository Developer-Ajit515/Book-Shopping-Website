using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Ecomm_Project_DataAccess_1.Migrations
{
    /// <inheritdoc />
    public partial class AddSelectedAddressId : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "SelectedAddressId",
                table: "OrderHeaders",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "SelectedAddressId",
                table: "OrderHeaders");
        }
    }
}
