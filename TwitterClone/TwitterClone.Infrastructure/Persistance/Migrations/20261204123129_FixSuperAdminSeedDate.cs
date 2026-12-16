using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TwitterClone.Infrastructure.Persistance.Migrations
{
    /// <inheritdoc />
    public partial class FixSuperAdminSeedDate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: new Guid("ebbfaa00-d5f2-4a8c-a193-4638935923b8"),
                column: "CreatedAt",
                value: new DateTime(2026, 11, 23, 0, 0, 0, 0, DateTimeKind.Utc));

            migrationBuilder.Sql("""
                INSERT INTO "UserRoles" ("UserId", "RoleId", "Id", "AssignedAt", "CreatedAt", "CreatedBy")
                SELECT u."Id", 'b6bbbcd6-0705-4373-bd09-d7df25cca2df', gen_random_uuid(), now(), now(), '00000000-0000-0000-0000-000000000000'
                FROM "Users" u
                WHERE NOT EXISTS (
                    SELECT 1 FROM "UserRoles" ur
                    WHERE ur."UserId" = u."Id" AND ur."RoleId" = 'b6bbbcd6-0705-4373-bd09-d7df25cca2df');
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: new Guid("ebbfaa00-d5f2-4a8c-a193-4638935923b8"),
                column: "CreatedAt",
                value: new DateTime(2026, 12, 2, 12, 3, 34, 388, DateTimeKind.Utc).AddTicks(5661));
        }
    }
}
