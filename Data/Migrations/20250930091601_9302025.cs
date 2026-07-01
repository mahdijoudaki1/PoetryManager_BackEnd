using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Data.Migrations
{
    public partial class _9302025 : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CollaborationRequestText",
                table: "InfoTranslation",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RequestText",
                table: "InfoTranslation",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CollaborationRequestText",
                table: "Info",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RequestText",
                table: "Info",
                type: "nvarchar(max)",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CollaborationRequestText",
                table: "InfoTranslation");

            migrationBuilder.DropColumn(
                name: "RequestText",
                table: "InfoTranslation");

            migrationBuilder.DropColumn(
                name: "CollaborationRequestText",
                table: "Info");

            migrationBuilder.DropColumn(
                name: "RequestText",
                table: "Info");
        }
    }
}
