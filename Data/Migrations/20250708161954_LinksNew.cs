using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Data.Migrations
{
    public partial class LinksNew : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Links_PoemText_PoemTextId",
                table: "Links");

            migrationBuilder.DropForeignKey(
                name: "FK_Links_PoemTextTranslation_PoemTextTranslationId",
                table: "Links");

            migrationBuilder.DropIndex(
                name: "IX_Links_PoemTextId",
                table: "Links");

            migrationBuilder.DropIndex(
                name: "IX_Links_PoemTextTranslationId",
                table: "Links");

            migrationBuilder.DropColumn(
                name: "PoemTextId",
                table: "Links");

            migrationBuilder.DropColumn(
                name: "PoemTextTranslationId",
                table: "Links");

            migrationBuilder.AddColumn<int>(
                name: "LanguageId",
                table: "Links",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "PoemId",
                table: "Links",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Links_LanguageId",
                table: "Links",
                column: "LanguageId");

            migrationBuilder.CreateIndex(
                name: "IX_Links_PoemId",
                table: "Links",
                column: "PoemId");

            migrationBuilder.AddForeignKey(
                name: "FK_Links_Language_LanguageId",
                table: "Links",
                column: "LanguageId",
                principalTable: "Language",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Links_Poem_PoemId",
                table: "Links",
                column: "PoemId",
                principalTable: "Poem",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Links_Language_LanguageId",
                table: "Links");

            migrationBuilder.DropForeignKey(
                name: "FK_Links_Poem_PoemId",
                table: "Links");

            migrationBuilder.DropIndex(
                name: "IX_Links_LanguageId",
                table: "Links");

            migrationBuilder.DropIndex(
                name: "IX_Links_PoemId",
                table: "Links");

            migrationBuilder.DropColumn(
                name: "LanguageId",
                table: "Links");

            migrationBuilder.DropColumn(
                name: "PoemId",
                table: "Links");

            migrationBuilder.AddColumn<int>(
                name: "PoemTextId",
                table: "Links",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "PoemTextTranslationId",
                table: "Links",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Links_PoemTextId",
                table: "Links",
                column: "PoemTextId");

            migrationBuilder.CreateIndex(
                name: "IX_Links_PoemTextTranslationId",
                table: "Links",
                column: "PoemTextTranslationId");

            migrationBuilder.AddForeignKey(
                name: "FK_Links_PoemText_PoemTextId",
                table: "Links",
                column: "PoemTextId",
                principalTable: "PoemText",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Links_PoemTextTranslation_PoemTextTranslationId",
                table: "Links",
                column: "PoemTextTranslationId",
                principalTable: "PoemTextTranslation",
                principalColumn: "Id");
        }
    }
}
