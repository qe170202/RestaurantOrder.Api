using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace RestaurantOrder.Api.Migrations
{
    /// <inheritdoc />
    public partial class SeedAdminAccount : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "CreatedAt", "CreatedByUserId", "Name", "PasswordHash", "Status", "StoreId", "UpdatedAt", "Username" },
                values: new object[] { 1L, new DateTime(2026, 1, 13, 9, 2, 27, 154, DateTimeKind.Utc).AddTicks(7904), null, "Default Admin", "PBKDF2$100000$JGBR6DRvJ2uhkeWO2TKtJg==$piOj047Fcl6ex36J0shv+6PRZA41bSiHOfLLalpJgiw=", "ACTIVE", null, null, "admin" });

            migrationBuilder.InsertData(
                table: "UserRoles",
                columns: new[] { "RoleId", "UserId" },
                values: new object[] { 1L, 1L });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "UserRoles",
                keyColumns: new[] { "RoleId", "UserId" },
                keyValues: new object[] { 1L, 1L });

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1L);
        }
    }
}
