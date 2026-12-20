using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Survey_Basket.API.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class SeedIdentityTables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "IsDefault", "IsDeleted", "Name", "NormalizedName" },
                values: new object[,]
                {
                    { "01a2933d-7857-77bb-8ea6-0ee29acd63ee", "01a2933d-7857-77bb-8ea6-0ee4a12d711b", false, false, "Admin", "ADMIN" },
                    { "01a2933d-7857-77bb-8ea6-0ee3e7328920", "01a2933d-7858-795e-8ae3-4389a8fd2763", true, false, "Member", "MEMBER" }
                });

            migrationBuilder.InsertData(
                table: "AspNetUsers",
                columns: new[] { "Id", "AccessFailedCount", "ConcurrencyStamp", "Email", "EmailConfirmed", "FirstName", "LastName", "LockoutEnabled", "LockoutEnd", "NormalizedEmail", "NormalizedUserName", "PasswordHash", "PhoneNumber", "PhoneNumberConfirmed", "SecurityStamp", "TwoFactorEnabled", "UserName" },
                values: new object[] { "01a2933d-7857-77bb-8ea6-0ee0b3cc5671", 0, "01a2933d-7857-77bb-8ea6-0ee11aae25ca", "admin@survey-basket.com", true, "Survey Basket", "Admin", false, null, "ADMIN@SURVEY-BASKET.COM", "ADMIN@SURVEY-BASKET.COM", "AQAAAAIAAYagAAAAEEM1RtRHmiUbVG310Kd81mUEYHDt5hq1gxGGi6PMllPBbV7FqCZfABb6mLgBfb6pRg==", null, false, "E93AE5FDB1F74BE0823D1D56D1C49A2B", false, "admin@survey-basket.com" });

            migrationBuilder.InsertData(
                table: "AspNetRoleClaims",
                columns: new[] { "Id", "ClaimType", "ClaimValue", "RoleId" },
                values: new object[,]
                {
                    { 1, "permissions", "polls:read", "01a2933d-7857-77bb-8ea6-0ee29acd63ee" },
                    { 2, "permissions", "polls:add", "01a2933d-7857-77bb-8ea6-0ee29acd63ee" },
                    { 3, "permissions", "polls:update", "01a2933d-7857-77bb-8ea6-0ee29acd63ee" },
                    { 4, "permissions", "polls:delete", "01a2933d-7857-77bb-8ea6-0ee29acd63ee" },
                    { 5, "permissions", "questions:read", "01a2933d-7857-77bb-8ea6-0ee29acd63ee" },
                    { 6, "permissions", "questions:add", "01a2933d-7857-77bb-8ea6-0ee29acd63ee" },
                    { 7, "permissions", "questions:update", "01a2933d-7857-77bb-8ea6-0ee29acd63ee" },
                    { 8, "permissions", "users:read", "01a2933d-7857-77bb-8ea6-0ee29acd63ee" },
                    { 9, "permissions", "users:add", "01a2933d-7857-77bb-8ea6-0ee29acd63ee" },
                    { 10, "permissions", "users:update", "01a2933d-7857-77bb-8ea6-0ee29acd63ee" },
                    { 11, "permissions", "roles:read", "01a2933d-7857-77bb-8ea6-0ee29acd63ee" },
                    { 12, "permissions", "roles:add", "01a2933d-7857-77bb-8ea6-0ee29acd63ee" },
                    { 13, "permissions", "roles:update", "01a2933d-7857-77bb-8ea6-0ee29acd63ee" },
                    { 14, "permissions", "results:read", "01a2933d-7857-77bb-8ea6-0ee29acd63ee" }
                });

            migrationBuilder.InsertData(
                table: "AspNetUserRoles",
                columns: new[] { "RoleId", "UserId" },
                values: new object[] { "01a2933d-7857-77bb-8ea6-0ee29acd63ee", "01a2933d-7857-77bb-8ea6-0ee0b3cc5671" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "AspNetRoleClaims",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "01a2933d-7857-77bb-8ea6-0ee3e7328920");

            migrationBuilder.DeleteData(
                table: "AspNetUserRoles",
                keyColumns: new[] { "RoleId", "UserId" },
                keyValues: new object[] { "01a2933d-7857-77bb-8ea6-0ee29acd63ee", "01a2933d-7857-77bb-8ea6-0ee0b3cc5671" });

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "01a2933d-7857-77bb-8ea6-0ee29acd63ee");

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "01a2933d-7857-77bb-8ea6-0ee0b3cc5671");
        }
    }
}
