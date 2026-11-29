using Lexlume.Domain.Enums;
using Lexlume.Persistence.Contexts;
using Lexlume.Persistence.Extensions;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Lexlume.Persistence.Migrations
{
    /// <inheritdoc />
    [DbContext(typeof(ApplicationDbContext))]
    [Migration("20261129185003_LEX-7_Vocabulary_German_English_Add")]
    public partial class LEX7_Vocabulary_German_English_Add : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Vocabulary",
                schema: "dbo",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    LanguageId = table.Column<int>(type: "int", nullable: false),
                    Word = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    PartOfSpeechId = table.Column<int>(type: "int", nullable: false),
                    WordTypeId = table.Column<int>(type: "int", nullable: false),
                    ParentVocabularyId = table.Column<long>(type: "bigint", nullable: true),
                    Example = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    LevelId = table.Column<int>(type: "int", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<long>(type: "bigint", nullable: false),
                    LastChangeOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LastChangeBy = table.Column<long>(type: "bigint", nullable: false),
                    DeletedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedBy = table.Column<long>(type: "bigint", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Vocabulary", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Vocabulary_User_CreatedBy",
                        column: x => x.CreatedBy,
                        principalSchema: "dbo",
                        principalTable: "User",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Vocabulary_User_DeletedBy",
                        column: x => x.DeletedBy,
                        principalSchema: "dbo",
                        principalTable: "User",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Vocabulary_User_LastChangeBy",
                        column: x => x.LastChangeBy,
                        principalSchema: "dbo",
                        principalTable: "User",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Vocabulary_Vocabulary_ParentVocabularyId",
                        column: x => x.ParentVocabularyId,
                        principalSchema: "dbo",
                        principalTable: "Vocabulary",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "EnglishVocabulary",
                schema: "dbo",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<long>(type: "bigint", nullable: false),
                    LastChangeOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LastChangeBy = table.Column<long>(type: "bigint", nullable: false),
                    DeletedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedBy = table.Column<long>(type: "bigint", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EnglishVocabulary", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EnglishVocabulary_User_CreatedBy",
                        column: x => x.CreatedBy,
                        principalSchema: "dbo",
                        principalTable: "User",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_EnglishVocabulary_User_DeletedBy",
                        column: x => x.DeletedBy,
                        principalSchema: "dbo",
                        principalTable: "User",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_EnglishVocabulary_User_LastChangeBy",
                        column: x => x.LastChangeBy,
                        principalSchema: "dbo",
                        principalTable: "User",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_EnglishVocabulary_Vocabulary_Id",
                        column: x => x.Id,
                        principalSchema: "dbo",
                        principalTable: "Vocabulary",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "GermanVocabulary",
                schema: "dbo",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false),
                    Article = table.Column<string>(type: "nvarchar(3)", maxLength: 3, nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<long>(type: "bigint", nullable: false),
                    LastChangeOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LastChangeBy = table.Column<long>(type: "bigint", nullable: false),
                    DeletedOn = table.Column<DateTime>(type: "datetime2", nullable: true),
                    DeletedBy = table.Column<long>(type: "bigint", nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GermanVocabulary", x => x.Id);
                    table.ForeignKey(
                        name: "FK_GermanVocabulary_User_CreatedBy",
                        column: x => x.CreatedBy,
                        principalSchema: "dbo",
                        principalTable: "User",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_GermanVocabulary_User_DeletedBy",
                        column: x => x.DeletedBy,
                        principalSchema: "dbo",
                        principalTable: "User",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_GermanVocabulary_User_LastChangeBy",
                        column: x => x.LastChangeBy,
                        principalSchema: "dbo",
                        principalTable: "User",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_GermanVocabulary_Vocabulary_Id",
                        column: x => x.Id,
                        principalSchema: "dbo",
                        principalTable: "Vocabulary",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_EnglishVocabulary_CreatedBy",
                schema: "dbo",
                table: "EnglishVocabulary",
                column: "CreatedBy");

            migrationBuilder.CreateIndex(
                name: "IX_EnglishVocabulary_DeletedBy",
                schema: "dbo",
                table: "EnglishVocabulary",
                column: "DeletedBy");

            migrationBuilder.CreateIndex(
                name: "IX_EnglishVocabulary_IsActive",
                schema: "dbo",
                table: "EnglishVocabulary",
                column: "IsActive",
                filter: "[IsActive] = 1");

            migrationBuilder.CreateIndex(
                name: "IX_EnglishVocabulary_LastChangeBy",
                schema: "dbo",
                table: "EnglishVocabulary",
                column: "LastChangeBy");

            migrationBuilder.CreateIndex(
                name: "IX_GermanVocabulary_CreatedBy",
                schema: "dbo",
                table: "GermanVocabulary",
                column: "CreatedBy");

            migrationBuilder.CreateIndex(
                name: "IX_GermanVocabulary_DeletedBy",
                schema: "dbo",
                table: "GermanVocabulary",
                column: "DeletedBy");

            migrationBuilder.CreateIndex(
                name: "IX_GermanVocabulary_IsActive",
                schema: "dbo",
                table: "GermanVocabulary",
                column: "IsActive",
                filter: "[IsActive] = 1");

            migrationBuilder.CreateIndex(
                name: "IX_GermanVocabulary_LastChangeBy",
                schema: "dbo",
                table: "GermanVocabulary",
                column: "LastChangeBy");

            migrationBuilder.CreateIndex(
                name: "IX_Vocabulary_CreatedBy",
                schema: "dbo",
                table: "Vocabulary",
                column: "CreatedBy");

            migrationBuilder.CreateIndex(
                name: "IX_Vocabulary_DeletedBy",
                schema: "dbo",
                table: "Vocabulary",
                column: "DeletedBy");

            migrationBuilder.CreateIndex(
                name: "IX_Vocabulary_IsActive",
                schema: "dbo",
                table: "Vocabulary",
                column: "IsActive",
                filter: "[IsActive] = 1");

            migrationBuilder.CreateIndex(
                name: "IX_Vocabulary_LastChangeBy",
                schema: "dbo",
                table: "Vocabulary",
                column: "LastChangeBy");

            migrationBuilder.CreateIndex(
                name: "IX_Vocabulary_ParentVocabularyId",
                schema: "dbo",
                table: "Vocabulary",
                column: "ParentVocabularyId");

            migrationBuilder.Up<eCEFRLevel>();
            migrationBuilder.Up<eLanguage>();
            migrationBuilder.Up<ePartOfSpeech>();
            migrationBuilder.Up<eWordType>();
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Down<eCEFRLevel>();
            migrationBuilder.Down<eLanguage>();
            migrationBuilder.Down<ePartOfSpeech>();
            migrationBuilder.Down<eWordType>();

            migrationBuilder.DropTable(
                name: "EnglishVocabulary",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "GermanVocabulary",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "Vocabulary",
                schema: "dbo");
        }
    }
}