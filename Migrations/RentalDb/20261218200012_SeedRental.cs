using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AspCoreFirstApp.Migrations.RentalDb
{
    /// <inheritdoc />
    public partial class SeedRental : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                schema: "rental",
                table: "Customers",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.UpdateData(
                schema: "rental",
                table: "Customers",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Email", "MembershipTypeId", "Name" },
                values: new object[] { "amal@example.com", 2, "Amal Ben Salah" });

            migrationBuilder.UpdateData(
                schema: "rental",
                table: "Customers",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Email", "MembershipTypeId", "Name" },
                values: new object[] { "youssef@example.com", 1, "Youssef Trabelsi" });

            migrationBuilder.UpdateData(
                schema: "rental",
                table: "MembershipTypes",
                keyColumn: "Id",
                keyValue: 1,
                column: "Name",
                value: "Standard");

            migrationBuilder.UpdateData(
                schema: "rental",
                table: "MembershipTypes",
                keyColumn: "Id",
                keyValue: 2,
                column: "Name",
                value: "Premium");

            migrationBuilder.UpdateData(
                schema: "rental",
                table: "MembershipTypes",
                keyColumn: "Id",
                keyValue: 3,
                column: "Name",
                value: "Gold");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                schema: "rental",
                table: "Customers",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Email", "MembershipTypeId", "Name" },
                values: new object[] { "amin@example.com", 3, "Amin" });

            migrationBuilder.UpdateData(
                schema: "rental",
                table: "Customers",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Email", "MembershipTypeId", "Name" },
                values: new object[] { "sara@example.com", 2, "Sara" });

            migrationBuilder.InsertData(
                schema: "rental",
                table: "Customers",
                columns: new[] { "Id", "Email", "MembershipTypeId", "Name" },
                values: new object[] { 3, "youssef@example.com", 1, "Youssef" });

            migrationBuilder.UpdateData(
                schema: "rental",
                table: "MembershipTypes",
                keyColumn: "Id",
                keyValue: 1,
                column: "Name",
                value: "Pay as You Go");

            migrationBuilder.UpdateData(
                schema: "rental",
                table: "MembershipTypes",
                keyColumn: "Id",
                keyValue: 2,
                column: "Name",
                value: "Monthly");

            migrationBuilder.UpdateData(
                schema: "rental",
                table: "MembershipTypes",
                keyColumn: "Id",
                keyValue: 3,
                column: "Name",
                value: "Annual");
        }
    }
}
