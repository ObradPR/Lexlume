using Lexlume.Common;
using Lexlume.Domain.Entities.Application;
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
    [Migration("20261129105706_LEX-2_SystemUser_Seed")]
    public partial class LEX2_SystemUser_Seed : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql($"""
                SET IDENTITY_INSERT [{Constants.DB_DEFAULT_SCHEMA}].[{nameof(User)}] ON;

                INSERT INTO [{Constants.DB_DEFAULT_SCHEMA}].[{nameof(User)}]
                (
                    [{nameof(User.Id)}],
                    [{nameof(User.FullName)}],
                    [{nameof(User.Username)}],
                    [{nameof(User.Email)}],
                    [{nameof(User.Password)}],
                    [{nameof(User.SystemRoleId)}],
                    [{nameof(User.CreatedBy)}],
                    [{nameof(User.LastChangeBy)}],
                    [{nameof(User.CreatedOn)}],
                    [{nameof(User.LastChangeOn)}],
                    [{nameof(User.IsActive)}]
                )
                VALUES
                (
                    {Constants.SYSTEM_USER_ID},
                    N'{Constants.SYSTEM_USER_USERNAME}',
                    N'{Constants.SYSTEM_USER_USERNAME}',
                    N'{Constants.SYSTEM_USER_EMAIL}',
                    N'UNUSABLE_PASSWORD',
                    0,
                    {Constants.SYSTEM_USER_ID},
                    {Constants.SYSTEM_USER_ID},
                    GETUTCDATE(),
                    GETUTCDATE(),
                    1
                );

                SET IDENTITY_INSERT [{Constants.DB_DEFAULT_SCHEMA}].[{nameof(User)}] OFF;
            """);

            migrationBuilder.Up<eUserGender>();
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql($"""
                DELETE FROM [{Constants.DB_DEFAULT_SCHEMA}].[{nameof(User)}]
                WHERE [{nameof(User.Id)}] = {Constants.SYSTEM_USER_ID};
            """);

            migrationBuilder.Down<eUserGender>();
        }
    }
}