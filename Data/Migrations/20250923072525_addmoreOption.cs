using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Data.Migrations
{
    public partial class addmoreOption : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_RequestAuthor_AspNetUsers_UserRequestId",
                table: "RequestAuthor");

            migrationBuilder.DropForeignKey(
                name: "FK_RequestAuthor_City_CityId",
                table: "RequestAuthor");

            migrationBuilder.DropForeignKey(
                name: "FK_RequestAuthor_Country_CountryId",
                table: "RequestAuthor");

            migrationBuilder.DropForeignKey(
                name: "FK_RequestPoem_AspNetUsers_UserRequestId",
                table: "RequestPoem");

            migrationBuilder.DropForeignKey(
                name: "FK_RequestPoemTranslation_AspNetUsers_UserRequestId",
                table: "RequestPoemTranslation");

            migrationBuilder.DropForeignKey(
                name: "FK_RequestPoemTranslation_Language_LanguageId",
                table: "RequestPoemTranslation");

            migrationBuilder.DropIndex(
                name: "IX_RequestPoemTranslation_UserRequestId",
                table: "RequestPoemTranslation");

            migrationBuilder.DropIndex(
                name: "IX_RequestPoem_UserRequestId",
                table: "RequestPoem");

            migrationBuilder.DropIndex(
                name: "IX_RequestAuthor_CityId",
                table: "RequestAuthor");

            migrationBuilder.DropIndex(
                name: "IX_RequestAuthor_CountryId",
                table: "RequestAuthor");

            migrationBuilder.DropIndex(
                name: "IX_RequestAuthor_UserRequestId",
                table: "RequestAuthor");

            migrationBuilder.DropColumn(
                name: "Status",
                table: "RequestPoemTranslation");

            migrationBuilder.DropColumn(
                name: "UserRequestId",
                table: "RequestPoemTranslation");

            migrationBuilder.DropColumn(
                name: "Comment",
                table: "RequestPoem");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                table: "RequestPoem");

            migrationBuilder.DropColumn(
                name: "Status",
                table: "RequestPoem");

            migrationBuilder.DropColumn(
                name: "UserRequestId",
                table: "RequestPoem");

            migrationBuilder.DropColumn(
                name: "CityId",
                table: "RequestAuthor");

            migrationBuilder.DropColumn(
                name: "CountryId",
                table: "RequestAuthor");

            migrationBuilder.DropColumn(
                name: "Status",
                table: "RequestAuthor");

            migrationBuilder.DropColumn(
                name: "UserRequestId",
                table: "RequestAuthor");

            migrationBuilder.RenameColumn(
                name: "Comment",
                table: "RequestPoemTranslation",
                newName: "Subject");

            migrationBuilder.RenameColumn(
                name: "Comment",
                table: "RequestAuthor",
                newName: "CountryName");

            migrationBuilder.AlterColumn<int>(
                name: "LanguageId",
                table: "RequestPoemTranslation",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<string>(
                name: "LanguageName",
                table: "RequestPoemTranslation",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CityName",
                table: "RequestAuthor",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsInterface",
                table: "Language",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "Url",
                table: "Banner",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "CollaborationRequests",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FullName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EmailAddress = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreateId = table.Column<int>(type: "int", nullable: false),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdateId = table.Column<int>(type: "int", nullable: true),
                    UpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CollaborationRequests", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Contacts",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FullName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EmailAddress = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PhoneNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreateId = table.Column<int>(type: "int", nullable: false),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdateId = table.Column<int>(type: "int", nullable: true),
                    UpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Contacts", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Info",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    InfoText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    HelpText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ConnectText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreateId = table.Column<int>(type: "int", nullable: false),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdateId = table.Column<int>(type: "int", nullable: true),
                    UpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Info", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "SocialNetwork",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    LinkImage = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Link = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreateId = table.Column<int>(type: "int", nullable: false),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdateId = table.Column<int>(type: "int", nullable: true),
                    UpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SocialNetwork", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "InfoTranslation",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    InfoText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    HelpText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ConnectText = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LanguageId = table.Column<int>(type: "int", nullable: false),
                    InfoId = table.Column<int>(type: "int", nullable: false),
                    CreateId = table.Column<int>(type: "int", nullable: false),
                    CreateDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdateId = table.Column<int>(type: "int", nullable: true),
                    UpdateDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InfoTranslation", x => x.Id);
                    table.ForeignKey(
                        name: "FK_InfoTranslation_Info_InfoId",
                        column: x => x.InfoId,
                        principalTable: "Info",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_InfoTranslation_Language_LanguageId",
                        column: x => x.LanguageId,
                        principalTable: "Language",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_InfoTranslation_InfoId",
                table: "InfoTranslation",
                column: "InfoId");

            migrationBuilder.CreateIndex(
                name: "IX_InfoTranslation_LanguageId",
                table: "InfoTranslation",
                column: "LanguageId");

            migrationBuilder.AddForeignKey(
                name: "FK_RequestPoemTranslation_Language_LanguageId",
                table: "RequestPoemTranslation",
                column: "LanguageId",
                principalTable: "Language",
                principalColumn: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_RequestPoemTranslation_Language_LanguageId",
                table: "RequestPoemTranslation");

            migrationBuilder.DropTable(
                name: "CollaborationRequests");

            migrationBuilder.DropTable(
                name: "Contacts");

            migrationBuilder.DropTable(
                name: "InfoTranslation");

            migrationBuilder.DropTable(
                name: "SocialNetwork");

            migrationBuilder.DropTable(
                name: "Info");

            migrationBuilder.DropColumn(
                name: "LanguageName",
                table: "RequestPoemTranslation");

            migrationBuilder.DropColumn(
                name: "CityName",
                table: "RequestAuthor");

            migrationBuilder.DropColumn(
                name: "IsInterface",
                table: "Language");

            migrationBuilder.DropColumn(
                name: "Url",
                table: "Banner");

            migrationBuilder.RenameColumn(
                name: "Subject",
                table: "RequestPoemTranslation",
                newName: "Comment");

            migrationBuilder.RenameColumn(
                name: "CountryName",
                table: "RequestAuthor",
                newName: "Comment");

            migrationBuilder.AlterColumn<int>(
                name: "LanguageId",
                table: "RequestPoemTranslation",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "Status",
                table: "RequestPoemTranslation",
                type: "bit",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "UserRequestId",
                table: "RequestPoemTranslation",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "Comment",
                table: "RequestPoem",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                table: "RequestPoem",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "Status",
                table: "RequestPoem",
                type: "bit",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "UserRequestId",
                table: "RequestPoem",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "CityId",
                table: "RequestAuthor",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "CountryId",
                table: "RequestAuthor",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<bool>(
                name: "Status",
                table: "RequestAuthor",
                type: "bit",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "UserRequestId",
                table: "RequestAuthor",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_RequestPoemTranslation_UserRequestId",
                table: "RequestPoemTranslation",
                column: "UserRequestId");

            migrationBuilder.CreateIndex(
                name: "IX_RequestPoem_UserRequestId",
                table: "RequestPoem",
                column: "UserRequestId");

            migrationBuilder.CreateIndex(
                name: "IX_RequestAuthor_CityId",
                table: "RequestAuthor",
                column: "CityId");

            migrationBuilder.CreateIndex(
                name: "IX_RequestAuthor_CountryId",
                table: "RequestAuthor",
                column: "CountryId");

            migrationBuilder.CreateIndex(
                name: "IX_RequestAuthor_UserRequestId",
                table: "RequestAuthor",
                column: "UserRequestId");

            migrationBuilder.AddForeignKey(
                name: "FK_RequestAuthor_AspNetUsers_UserRequestId",
                table: "RequestAuthor",
                column: "UserRequestId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_RequestAuthor_City_CityId",
                table: "RequestAuthor",
                column: "CityId",
                principalTable: "City",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_RequestAuthor_Country_CountryId",
                table: "RequestAuthor",
                column: "CountryId",
                principalTable: "Country",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_RequestPoem_AspNetUsers_UserRequestId",
                table: "RequestPoem",
                column: "UserRequestId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_RequestPoemTranslation_AspNetUsers_UserRequestId",
                table: "RequestPoemTranslation",
                column: "UserRequestId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_RequestPoemTranslation_Language_LanguageId",
                table: "RequestPoemTranslation",
                column: "LanguageId",
                principalTable: "Language",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
