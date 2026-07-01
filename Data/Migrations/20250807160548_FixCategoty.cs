using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Data.Migrations
{
    public partial class FixCategoty : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Poem_CategoryTitle_CategoryId",
                table: "Poem");

            migrationBuilder.RenameColumn(
                name: "CategoryId",
                table: "Poem",
                newName: "CategoryTreeId");

            migrationBuilder.RenameIndex(
                name: "IX_Poem_CategoryId",
                table: "Poem",
                newName: "IX_Poem_CategoryTreeId");

            migrationBuilder.CreateTable(
                name: "CategoryTree",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CategoryTreeSId = table.Column<int>(type: "int", nullable: true),
                    CategoryTitleId = table.Column<int>(type: "int", nullable: false),
                    CreateId = table.Column<int>(type: "int", nullable: false),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdateId = table.Column<int>(type: "int", nullable: true),
                    UpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CategoryTree", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CategoryTree_CategoryTitle_CategoryTitleId",
                        column: x => x.CategoryTitleId,
                        principalTable: "CategoryTitle",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CategoryTree_CategoryTree_CategoryTreeSId",
                        column: x => x.CategoryTreeSId,
                        principalTable: "CategoryTree",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_CategoryTree_CategoryTitleId",
                table: "CategoryTree",
                column: "CategoryTitleId");

            migrationBuilder.CreateIndex(
                name: "IX_CategoryTree_CategoryTreeSId",
                table: "CategoryTree",
                column: "CategoryTreeSId");

            migrationBuilder.AddForeignKey(
                name: "FK_Poem_CategoryTree_CategoryTreeId",
                table: "Poem",
                column: "CategoryTreeId",
                principalTable: "CategoryTree",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Poem_CategoryTree_CategoryTreeId",
                table: "Poem");

            migrationBuilder.DropTable(
                name: "CategoryTree");

            migrationBuilder.RenameColumn(
                name: "CategoryTreeId",
                table: "Poem",
                newName: "CategoryId");

            migrationBuilder.RenameIndex(
                name: "IX_Poem_CategoryTreeId",
                table: "Poem",
                newName: "IX_Poem_CategoryId");

            migrationBuilder.AddForeignKey(
                name: "FK_Poem_CategoryTitle_CategoryId",
                table: "Poem",
                column: "CategoryId",
                principalTable: "CategoryTitle",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
