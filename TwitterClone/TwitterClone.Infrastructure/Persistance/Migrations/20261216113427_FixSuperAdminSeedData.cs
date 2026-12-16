using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TwitterClone.Infrastructure.Persistance.Migrations
{
    /// <inheritdoc />
    public partial class FixSuperAdminSeedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("3150d14e-1881-4b28-a637-85b070c77f07"),
                column: "CreatedAt",
                value: new DateTime(2026, 12, 26, 0, 0, 0, 0, DateTimeKind.Utc));

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("3f4a3310-b7e6-4680-94da-9f37833b4113"),
                column: "CreatedAt",
                value: new DateTime(2026, 12, 26, 0, 0, 0, 0, DateTimeKind.Utc));

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("9f073bd3-26f4-45a7-92bc-3acac0bfe715"),
                column: "CreatedAt",
                value: new DateTime(2026, 12, 26, 0, 0, 0, 0, DateTimeKind.Utc));

            migrationBuilder.UpdateData(
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("0985ea89-e859-421c-ac32-d25ae956464e"),
                column: "CreatedAt",
                value: new DateTime(2026, 12, 26, 0, 0, 0, 0, DateTimeKind.Utc));

            migrationBuilder.UpdateData(
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("1401901b-3fe6-4e3f-9854-9c31338de432"),
                column: "CreatedAt",
                value: new DateTime(2026, 12, 26, 0, 0, 0, 0, DateTimeKind.Utc));

            migrationBuilder.UpdateData(
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("3850ecbd-8ed0-4f76-a437-e566fd5ed490"),
                column: "CreatedAt",
                value: new DateTime(2026, 12, 26, 0, 0, 0, 0, DateTimeKind.Utc));

            migrationBuilder.UpdateData(
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("9f09f2e7-1255-4c97-8a05-3369f1b6290f"),
                column: "CreatedAt",
                value: new DateTime(2026, 12, 26, 0, 0, 0, 0, DateTimeKind.Utc));

            migrationBuilder.UpdateData(
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("dbf270d8-faf9-4f66-a180-72f543824190"),
                column: "CreatedAt",
                value: new DateTime(2026, 12, 26, 0, 0, 0, 0, DateTimeKind.Utc));

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: new Guid("784c2c7c-f2a0-4050-b3f7-0b20e21d46e3"),
                column: "CreatedAt",
                value: new DateTime(2026, 12, 26, 0, 0, 0, 0, DateTimeKind.Utc));

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: new Guid("b6bbbcd6-0705-4373-bd09-d7df25cca2df"),
                column: "CreatedAt",
                value: new DateTime(2026, 12, 26, 0, 0, 0, 0, DateTimeKind.Utc));

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: new Guid("dc85b434-de09-44e5-9ed1-5886e21421ae"),
                column: "CreatedAt",
                value: new DateTime(2026, 12, 26, 0, 0, 0, 0, DateTimeKind.Utc));

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: new Guid("ebbfaa00-d5f2-4a8c-a193-4638935923b8"),
                column: "CreatedAt",
                value: new DateTime(2026, 12, 26, 0, 0, 0, 0, DateTimeKind.Utc));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("3150d14e-1881-4b28-a637-85b070c77f07"),
                column: "CreatedAt",
                value: new DateTime(2026, 11, 23, 0, 0, 0, 0, DateTimeKind.Utc));

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("3f4a3310-b7e6-4680-94da-9f37833b4113"),
                column: "CreatedAt",
                value: new DateTime(2026, 11, 23, 0, 0, 0, 0, DateTimeKind.Utc));

            migrationBuilder.UpdateData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("9f073bd3-26f4-45a7-92bc-3acac0bfe715"),
                column: "CreatedAt",
                value: new DateTime(2026, 11, 23, 0, 0, 0, 0, DateTimeKind.Utc));

            migrationBuilder.UpdateData(
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("0985ea89-e859-421c-ac32-d25ae956464e"),
                column: "CreatedAt",
                value: new DateTime(2026, 11, 23, 0, 0, 0, 0, DateTimeKind.Utc));

            migrationBuilder.UpdateData(
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("1401901b-3fe6-4e3f-9854-9c31338de432"),
                column: "CreatedAt",
                value: new DateTime(2026, 11, 23, 0, 0, 0, 0, DateTimeKind.Utc));

            migrationBuilder.UpdateData(
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("3850ecbd-8ed0-4f76-a437-e566fd5ed490"),
                column: "CreatedAt",
                value: new DateTime(2026, 11, 23, 0, 0, 0, 0, DateTimeKind.Utc));

            migrationBuilder.UpdateData(
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("9f09f2e7-1255-4c97-8a05-3369f1b6290f"),
                column: "CreatedAt",
                value: new DateTime(2026, 11, 23, 0, 0, 0, 0, DateTimeKind.Utc));

            migrationBuilder.UpdateData(
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("dbf270d8-faf9-4f66-a180-72f543824190"),
                column: "CreatedAt",
                value: new DateTime(2026, 11, 23, 0, 0, 0, 0, DateTimeKind.Utc));

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: new Guid("784c2c7c-f2a0-4050-b3f7-0b20e21d46e3"),
                column: "CreatedAt",
                value: new DateTime(2026, 11, 23, 0, 0, 0, 0, DateTimeKind.Utc));

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: new Guid("b6bbbcd6-0705-4373-bd09-d7df25cca2df"),
                column: "CreatedAt",
                value: new DateTime(2026, 11, 23, 0, 0, 0, 0, DateTimeKind.Utc));

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: new Guid("dc85b434-de09-44e5-9ed1-5886e21421ae"),
                column: "CreatedAt",
                value: new DateTime(2026, 11, 23, 0, 0, 0, 0, DateTimeKind.Utc));

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: new Guid("ebbfaa00-d5f2-4a8c-a193-4638935923b8"),
                column: "CreatedAt",
                value: new DateTime(2026, 11, 23, 0, 0, 0, 0, DateTimeKind.Utc));
        }
    }
}
