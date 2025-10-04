using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace App.Infra.Data.SqlServer.EF.Migrations
{
    /// <inheritdoc />
    public partial class FixAddCheat : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Details",
                table: "Cheats",
                newName: "DetailsFa");

            migrationBuilder.AddColumn<string>(
                name: "DetailsEn",
                table: "Cheats",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DetailsEn",
                table: "Cheats");

            migrationBuilder.RenameColumn(
                name: "DetailsFa",
                table: "Cheats",
                newName: "Details");
        }
    }
}
