using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Ecomm_Project_DataAccess_1.Migrations
{
    /// <inheritdoc />
    public partial class AddCanceledDateOrderHeader : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "CancelledDate",
                table: "OrderHeaders",
                type: "datetime2",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CancelledDate",
                table: "OrderHeaders");
        }
    }
}
