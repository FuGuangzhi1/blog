using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Blog.Fu.EFCore.Migrations
{
    /// <inheritdoc />
    public partial class AddSecurityHardening : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "TestTable",
                keyColumn: "ID",
                keyValue: new Guid("00000000-0000-0000-0000-000000000300"));

            migrationBuilder.DeleteData(
                table: "TestTable",
                keyColumn: "ID",
                keyValue: new Guid("00000000-0000-0000-0000-000000000301"));

            migrationBuilder.DeleteData(
                table: "TestTable",
                keyColumn: "ID",
                keyValue: new Guid("00000000-0000-0000-0000-000000000302"));

            migrationBuilder.DeleteData(
                table: "TestTable",
                keyColumn: "ID",
                keyValue: new Guid("00000000-0000-0000-0000-000000000303"));

            migrationBuilder.DeleteData(
                table: "TestTable",
                keyColumn: "ID",
                keyValue: new Guid("00000000-0000-0000-0000-000000000304"));

            migrationBuilder.AddColumn<int>(
                name: "FailedLoginCount",
                table: "User",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "LockoutEnd",
                table: "User",
                type: "TEXT",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "User",
                keyColumn: "ID",
                keyValue: new Guid("00000000-0000-0000-0000-000000000010"),
                columns: new[] { "FailedLoginCount", "LockoutEnd" },
                values: new object[] { 0, null });

            migrationBuilder.UpdateData(
                table: "User",
                keyColumn: "ID",
                keyValue: new Guid("00000000-0000-0000-0000-000000000100"),
                columns: new[] { "FailedLoginCount", "LockoutEnd" },
                values: new object[] { 0, null });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "FailedLoginCount",
                table: "User");

            migrationBuilder.DropColumn(
                name: "LockoutEnd",
                table: "User");

            migrationBuilder.InsertData(
                table: "TestTable",
                columns: new[] { "ID", "BoolTest", "CreateTime", "Creator", "CreatorID", "DateTimeTest", "EmptyTest", "IntTest", "IsDeleted", "LastModified", "LastModifiedID", "NullTest", "StringTest", "UpdateTime" },
                values: new object[,]
                {
                    { new Guid("00000000-0000-0000-0000-000000000300"), true, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "System", null, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "", 1, false, null, null, null, "帅哥1", null },
                    { new Guid("00000000-0000-0000-0000-000000000301"), false, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "System", null, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "", 2, false, null, null, null, "帅哥2", null },
                    { new Guid("00000000-0000-0000-0000-000000000302"), false, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "System", null, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "", 3, false, null, null, null, "帅哥3", null },
                    { new Guid("00000000-0000-0000-0000-000000000303"), true, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "System", null, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "", 4, false, null, null, null, "帅哥4", null },
                    { new Guid("00000000-0000-0000-0000-000000000304"), true, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "System", null, new DateTime(2024, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "", 5, false, null, null, null, "帅哥5", null }
                });
        }
    }
}
