using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GymManagmentSystem.Migrations
{
    /// <inheritdoc />
    public partial class RenameOFBithDAY : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "DateOfBith",
                table: "Trainers",
                newName: "DateOfBirth");

            migrationBuilder.RenameColumn(
                name: "DateOfBith",
                table: "Members",
                newName: "DateOfBirth");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "DateOfBirth",
                table: "Trainers",
                newName: "DateOfBith");

            migrationBuilder.RenameColumn(
                name: "DateOfBirth",
                table: "Members",
                newName: "DateOfBith");
        }
    }
}
