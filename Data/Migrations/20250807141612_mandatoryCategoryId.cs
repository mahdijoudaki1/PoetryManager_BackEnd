using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Data.Migrations
{
    public partial class mandatoryCategoryId : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CategoryTranslation_CategoryTitle_CategoryTitleId",
                table: "CategoryTranslation");

            migrationBuilder.AlterColumn<int>(
                name: "CategoryTitleId",
                table: "CategoryTranslation",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_CategoryTranslation_CategoryTitle_CategoryTitleId",
                table: "CategoryTranslation",
                column: "CategoryTitleId",
                principalTable: "CategoryTitle",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CategoryTranslation_CategoryTitle_CategoryTitleId",
                table: "CategoryTranslation");

            migrationBuilder.AlterColumn<int>(
                name: "CategoryTitleId",
                table: "CategoryTranslation",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddForeignKey(
                name: "FK_CategoryTranslation_CategoryTitle_CategoryTitleId",
                table: "CategoryTranslation",
                column: "CategoryTitleId",
                principalTable: "CategoryTitle",
                principalColumn: "Id");
        }
    }
}
