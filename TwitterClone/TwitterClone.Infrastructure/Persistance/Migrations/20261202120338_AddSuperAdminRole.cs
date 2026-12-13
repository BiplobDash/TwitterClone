using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace TwitterClone.Infrastructure.Persistance.Migrations
{
    /// <inheritdoc />
    public partial class AddSuperAdminRole : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000001"));

            migrationBuilder.DeleteData(
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000002"));

            migrationBuilder.DeleteData(
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("10000000-0000-0000-0000-000000000003"));

            migrationBuilder.DeleteData(
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000001"));

            migrationBuilder.DeleteData(
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("20000000-0000-0000-0000-000000000002"));

            migrationBuilder.DeleteData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-333333333333"));

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"));

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"));

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("cccccccc-cccc-cccc-cccc-cccccccccccc"));

            migrationBuilder.DeleteData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111111"));

            migrationBuilder.DeleteData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222222"));

            migrationBuilder.InsertData(
                table: "Permissions",
                columns: new[] { "Id", "CreatedAt", "CreatedBy", "ModifiedAt", "ModifiedBy", "Name" },
                values: new object[,]
                {
                    { new Guid("3150d14e-1881-4b28-a637-85b070c77f07"), new DateTime(2026, 11, 23, 0, 0, 0, 0, DateTimeKind.Utc), new Guid("00000000-0000-0000-0000-000000000000"), null, null, "users.delete" },
                    { new Guid("3f4a3310-b7e6-4680-94da-9f37833b4113"), new DateTime(2026, 11, 23, 0, 0, 0, 0, DateTimeKind.Utc), new Guid("00000000-0000-0000-0000-000000000000"), null, null, "roles.manage" },
                    { new Guid("9f073bd3-26f4-45a7-92bc-3acac0bfe715"), new DateTime(2026, 11, 23, 0, 0, 0, 0, DateTimeKind.Utc), new Guid("00000000-0000-0000-0000-000000000000"), null, null, "users.read" }
                });

            migrationBuilder.InsertData(
                table: "Roles",
                columns: new[] { "Id", "CreatedAt", "CreatedBy", "ModifiedAt", "ModifiedBy", "Name" },
                values: new object[,]
                {
                    { new Guid("784c2c7c-f2a0-4050-b3f7-0b20e21d46e3"), new DateTime(2026, 11, 23, 0, 0, 0, 0, DateTimeKind.Utc), new Guid("00000000-0000-0000-0000-000000000000"), null, null, "Moderator" },
                    { new Guid("b6bbbcd6-0705-4373-bd09-d7df25cca2df"), new DateTime(2026, 11, 23, 0, 0, 0, 0, DateTimeKind.Utc), new Guid("00000000-0000-0000-0000-000000000000"), null, null, "User" },
                    { new Guid("dc85b434-de09-44e5-9ed1-5886e21421ae"), new DateTime(2026, 11, 23, 0, 0, 0, 0, DateTimeKind.Utc), new Guid("00000000-0000-0000-0000-000000000000"), null, null, "Admin" },
                    { new Guid("ebbfaa00-d5f2-4a8c-a193-4638935923b8"), new DateTime(2026, 12, 2, 12, 3, 34, 388, DateTimeKind.Utc).AddTicks(5661), new Guid("00000000-0000-0000-0000-000000000000"), null, null, "SuperAdmin" }
                });

            migrationBuilder.InsertData(
                table: "RolePermissions",
                columns: new[] { "Id", "CreatedAt", "CreatedBy", "ModifiedAt", "ModifiedBy", "PermissionId", "RoleId" },
                values: new object[,]
                {
                    { new Guid("0985ea89-e859-421c-ac32-d25ae956464e"), new DateTime(2026, 11, 23, 0, 0, 0, 0, DateTimeKind.Utc), new Guid("00000000-0000-0000-0000-000000000000"), null, null, new Guid("9f073bd3-26f4-45a7-92bc-3acac0bfe715"), new Guid("dc85b434-de09-44e5-9ed1-5886e21421ae") },
                    { new Guid("1401901b-3fe6-4e3f-9854-9c31338de432"), new DateTime(2026, 11, 23, 0, 0, 0, 0, DateTimeKind.Utc), new Guid("00000000-0000-0000-0000-000000000000"), null, null, new Guid("3150d14e-1881-4b28-a637-85b070c77f07"), new Guid("dc85b434-de09-44e5-9ed1-5886e21421ae") },
                    { new Guid("3850ecbd-8ed0-4f76-a437-e566fd5ed490"), new DateTime(2026, 11, 23, 0, 0, 0, 0, DateTimeKind.Utc), new Guid("00000000-0000-0000-0000-000000000000"), null, null, new Guid("3f4a3310-b7e6-4680-94da-9f37833b4113"), new Guid("dc85b434-de09-44e5-9ed1-5886e21421ae") },
                    { new Guid("9f09f2e7-1255-4c97-8a05-3369f1b6290f"), new DateTime(2026, 11, 23, 0, 0, 0, 0, DateTimeKind.Utc), new Guid("00000000-0000-0000-0000-000000000000"), null, null, new Guid("9f073bd3-26f4-45a7-92bc-3acac0bfe715"), new Guid("784c2c7c-f2a0-4050-b3f7-0b20e21d46e3") },
                    { new Guid("dbf270d8-faf9-4f66-a180-72f543824190"), new DateTime(2026, 11, 23, 0, 0, 0, 0, DateTimeKind.Utc), new Guid("00000000-0000-0000-0000-000000000000"), null, null, new Guid("3150d14e-1881-4b28-a637-85b070c77f07"), new Guid("784c2c7c-f2a0-4050-b3f7-0b20e21d46e3") }
                });


            // Every existing user gets the "User" role (SeedData.UserRoleId).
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
            migrationBuilder.DeleteData(
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("0985ea89-e859-421c-ac32-d25ae956464e"));

            migrationBuilder.DeleteData(
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("1401901b-3fe6-4e3f-9854-9c31338de432"));

            migrationBuilder.DeleteData(
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("3850ecbd-8ed0-4f76-a437-e566fd5ed490"));

            migrationBuilder.DeleteData(
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("9f09f2e7-1255-4c97-8a05-3369f1b6290f"));

            migrationBuilder.DeleteData(
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: new Guid("dbf270d8-faf9-4f66-a180-72f543824190"));

            migrationBuilder.DeleteData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: new Guid("b6bbbcd6-0705-4373-bd09-d7df25cca2df"));

            migrationBuilder.DeleteData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: new Guid("ebbfaa00-d5f2-4a8c-a193-4638935923b8"));

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("3150d14e-1881-4b28-a637-85b070c77f07"));

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("3f4a3310-b7e6-4680-94da-9f37833b4113"));

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: new Guid("9f073bd3-26f4-45a7-92bc-3acac0bfe715"));

            migrationBuilder.DeleteData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: new Guid("784c2c7c-f2a0-4050-b3f7-0b20e21d46e3"));

            migrationBuilder.DeleteData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: new Guid("dc85b434-de09-44e5-9ed1-5886e21421ae"));

            migrationBuilder.InsertData(
                table: "Permissions",
                columns: new[] { "Id", "CreatedAt", "CreatedBy", "ModifiedAt", "ModifiedBy", "Name" },
                values: new object[,]
                {
                    { new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"), new DateTime(2026, 11, 30, 7, 57, 42, 787, DateTimeKind.Utc).AddTicks(7106), new Guid("00000000-0000-0000-0000-000000000000"), null, null, "users.read" },
                    { new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"), new DateTime(2026, 11, 30, 7, 57, 42, 787, DateTimeKind.Utc).AddTicks(8921), new Guid("00000000-0000-0000-0000-000000000000"), null, null, "users.delete" },
                    { new Guid("cccccccc-cccc-cccc-cccc-cccccccccccc"), new DateTime(2026, 11, 30, 7, 57, 42, 787, DateTimeKind.Utc).AddTicks(8925), new Guid("00000000-0000-0000-0000-000000000000"), null, null, "roles.manage" }
                });

            migrationBuilder.InsertData(
                table: "Roles",
                columns: new[] { "Id", "CreatedAt", "CreatedBy", "ModifiedAt", "ModifiedBy", "Name" },
                values: new object[,]
                {
                    { new Guid("11111111-1111-1111-1111-111111111111"), new DateTime(2026, 11, 30, 7, 57, 42, 789, DateTimeKind.Utc).AddTicks(5964), new Guid("00000000-0000-0000-0000-000000000000"), null, null, "Admin" },
                    { new Guid("22222222-2222-2222-2222-222222222222"), new DateTime(2026, 11, 30, 7, 57, 42, 789, DateTimeKind.Utc).AddTicks(6508), new Guid("00000000-0000-0000-0000-000000000000"), null, null, "Moderator" },
                    { new Guid("33333333-3333-3333-3333-333333333333"), new DateTime(2026, 11, 30, 7, 57, 42, 789, DateTimeKind.Utc).AddTicks(6510), new Guid("00000000-0000-0000-0000-000000000000"), null, null, "User" }
                });

            migrationBuilder.InsertData(
                table: "RolePermissions",
                columns: new[] { "Id", "CreatedAt", "CreatedBy", "ModifiedAt", "ModifiedBy", "PermissionId", "RoleId" },
                values: new object[,]
                {
                    { new Guid("10000000-0000-0000-0000-000000000001"), new DateTime(2026, 11, 30, 7, 57, 42, 794, DateTimeKind.Utc).AddTicks(7006), new Guid("00000000-0000-0000-0000-000000000000"), null, null, new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"), new Guid("11111111-1111-1111-1111-111111111111") },
                    { new Guid("10000000-0000-0000-0000-000000000002"), new DateTime(2026, 11, 30, 7, 57, 42, 794, DateTimeKind.Utc).AddTicks(8052), new Guid("00000000-0000-0000-0000-000000000000"), null, null, new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"), new Guid("11111111-1111-1111-1111-111111111111") },
                    { new Guid("10000000-0000-0000-0000-000000000003"), new DateTime(2026, 11, 30, 7, 57, 42, 794, DateTimeKind.Utc).AddTicks(8106), new Guid("00000000-0000-0000-0000-000000000000"), null, null, new Guid("cccccccc-cccc-cccc-cccc-cccccccccccc"), new Guid("11111111-1111-1111-1111-111111111111") },
                    { new Guid("20000000-0000-0000-0000-000000000001"), new DateTime(2026, 11, 30, 7, 57, 42, 794, DateTimeKind.Utc).AddTicks(8108), new Guid("00000000-0000-0000-0000-000000000000"), null, null, new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"), new Guid("22222222-2222-2222-2222-222222222222") },
                    { new Guid("20000000-0000-0000-0000-000000000002"), new DateTime(2026, 11, 30, 7, 57, 42, 794, DateTimeKind.Utc).AddTicks(8109), new Guid("00000000-0000-0000-0000-000000000000"), null, null, new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"), new Guid("22222222-2222-2222-2222-222222222222") }
                });
        }
    }
}
