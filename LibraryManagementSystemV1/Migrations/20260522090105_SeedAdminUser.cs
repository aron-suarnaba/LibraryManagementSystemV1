using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace LibraryManagementSystemV1.Migrations
{
    /// <inheritdoc />
    public partial class SeedAdminUser : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Authentications",
                columns: new[] { "Id", "CreatedAt", "Email", "LastLogin", "PasswordHash", "UserRole", "Username" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 5, 22, 0, 0, 0, 0, DateTimeKind.Utc), "superadmin@library.com", null, "$2a$11$hBca3//Dj470/EmhTgMll.5/qwdA6IIDQglUSrF0iYiHNtB4B0aYW", "Superadmin", "Super Admin" },
                    { 2, new DateTime(2026, 5, 22, 0, 0, 0, 0, DateTimeKind.Utc), "admin@library.com", null, "$2a$11$4kXqj3H95IHYAbUD9EZMPOZTO6XWNlEw2Ceg4G4LeLPx3zI5YcKjO", "Admin", "Admin" },
                    { 3, new DateTime(2026, 5, 22, 0, 0, 0, 0, DateTimeKind.Utc), "user@library.com", null, "$2a$11$e5383GLFV2QngfYGF8feguwPlfbb3g920EWq1WIS22TZJ40UnEO7q", "User", "User" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Authentications",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Authentications",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Authentications",
                keyColumn: "Id",
                keyValue: 3);
        }
    }
}
