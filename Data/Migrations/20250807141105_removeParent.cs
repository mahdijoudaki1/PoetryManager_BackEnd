using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Data.Migrations
{
    public partial class removeParent : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CategoryTranslation_Category_CategoryId",
                table: "CategoryTranslation");

            migrationBuilder.DropForeignKey(
                name: "FK_Poem_Category_CategoryId",
                table: "Poem");

            migrationBuilder.DropTable(
                name: "Category");

            migrationBuilder.DropIndex(
                name: "IX_CategoryTranslation_CategoryId",
                table: "CategoryTranslation");

            migrationBuilder.DropColumn(
                name: "CategoryId",
                table: "CategoryTranslation");

            migrationBuilder.AddColumn<int>(
                name: "CategoryTitleId",
                table: "CategoryTranslation",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "CategoryTitle",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Symbol = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreateId = table.Column<int>(type: "int", nullable: false),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdateId = table.Column<int>(type: "int", nullable: true),
                    UpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CategoryTitle", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_CategoryTranslation_CategoryTitleId",
                table: "CategoryTranslation",
                column: "CategoryTitleId");

            migrationBuilder.AddForeignKey(
                name: "FK_CategoryTranslation_CategoryTitle_CategoryTitleId",
                table: "CategoryTranslation",
                column: "CategoryTitleId",
                principalTable: "CategoryTitle",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Poem_CategoryTitle_CategoryId",
                table: "Poem",
                column: "CategoryId",
                principalTable: "CategoryTitle",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CategoryTranslation_CategoryTitle_CategoryTitleId",
                table: "CategoryTranslation");

            migrationBuilder.DropForeignKey(
                name: "FK_Poem_CategoryTitle_CategoryId",
                table: "Poem");

            migrationBuilder.DropTable(
                name: "CategoryTitle");

            migrationBuilder.DropIndex(
                name: "IX_CategoryTranslation_CategoryTitleId",
                table: "CategoryTranslation");

            migrationBuilder.DropColumn(
                name: "CategoryTitleId",
                table: "CategoryTranslation");

            migrationBuilder.AddColumn<int>(
                name: "CategoryId",
                table: "CategoryTranslation",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "Category",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CategoryParentId = table.Column<int>(type: "int", nullable: true),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreateId = table.Column<int>(type: "int", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    Symbol = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    UpdateId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Category", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Category_Category_CategoryParentId",
                        column: x => x.CategoryParentId,
                        principalTable: "Category",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_CategoryTranslation_CategoryId",
                table: "CategoryTranslation",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_Category_CategoryParentId",
                table: "Category",
                column: "CategoryParentId");

            migrationBuilder.AddForeignKey(
                name: "FK_CategoryTranslation_Category_CategoryId",
                table: "CategoryTranslation",
                column: "CategoryId",
                principalTable: "Category",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Poem_Category_CategoryId",
                table: "Poem",
                column: "CategoryId",
                principalTable: "Category",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
