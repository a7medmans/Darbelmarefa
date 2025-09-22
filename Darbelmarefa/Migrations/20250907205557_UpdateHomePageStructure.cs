using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Darbelmarefa.Migrations
{
    /// <inheritdoc />
    public partial class UpdateHomePageStructure : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CityName",
                table: "Requests");

            migrationBuilder.DropColumn(
                name: "MessageText",
                table: "Requests");

            migrationBuilder.DropColumn(
                name: "NeighborhoodName",
                table: "Requests");

            migrationBuilder.DropColumn(
                name: "SelectedDays",
                table: "Requests");

            migrationBuilder.RenameColumn(
                name: "Subjects",
                table: "Requests",
                newName: "Subject");

            migrationBuilder.RenameColumn(
                name: "Stages",
                table: "Requests",
                newName: "Stage");

            migrationBuilder.RenameColumn(
                name: "SentDate",
                table: "Requests",
                newName: "CreatedDate");

            migrationBuilder.RenameColumn(
                name: "DaysPerWeek",
                table: "Requests",
                newName: "NeighborhoodId");

            migrationBuilder.AddColumn<int>(
                name: "CityId",
                table: "Requests",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CityId",
                table: "Requests");

            migrationBuilder.RenameColumn(
                name: "Subject",
                table: "Requests",
                newName: "Subjects");

            migrationBuilder.RenameColumn(
                name: "Stage",
                table: "Requests",
                newName: "Stages");

            migrationBuilder.RenameColumn(
                name: "NeighborhoodId",
                table: "Requests",
                newName: "DaysPerWeek");

            migrationBuilder.RenameColumn(
                name: "CreatedDate",
                table: "Requests",
                newName: "SentDate");

            migrationBuilder.AddColumn<string>(
                name: "CityName",
                table: "Requests",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "MessageText",
                table: "Requests",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "NeighborhoodName",
                table: "Requests",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "SelectedDays",
                table: "Requests",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }
    }
}
