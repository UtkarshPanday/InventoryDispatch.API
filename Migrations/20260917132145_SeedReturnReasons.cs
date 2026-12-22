using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace InventoryDispatch.API.Migrations
{
    /// <inheritdoc />
    public partial class SeedReturnReasons : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // migrationBuilder.Sql("DELETE FROM return_reasons WHERE id IN (1,2,3,4,5,6);");
            /*
            migrationBuilder.InsertData(
                table: "return_reasons",
                columns: new[] { "id", "created_at", "reason_name", "status", "updated_at" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 9, 17, 13, 21, 44, 826, DateTimeKind.Utc).AddTicks(4489), "Damaged Product", true, new DateTime(2026, 9, 17, 13, 21, 44, 826, DateTimeKind.Utc).AddTicks(4499) },
                    { 2, new DateTime(2026, 9, 17, 13, 21, 44, 826, DateTimeKind.Utc).AddTicks(4502), "Wrong Product", true, new DateTime(2026, 9, 17, 13, 21, 44, 826, DateTimeKind.Utc).AddTicks(4503) },
                    { 3, new DateTime(2026, 9, 17, 13, 21, 44, 826, DateTimeKind.Utc).AddTicks(4504), "Customer Return", true, new DateTime(2026, 9, 17, 13, 21, 44, 826, DateTimeKind.Utc).AddTicks(4504) },
                    { 4, new DateTime(2026, 9, 17, 13, 21, 44, 826, DateTimeKind.Utc).AddTicks(4505), "Expired Product", true, new DateTime(2026, 9, 17, 13, 21, 44, 826, DateTimeKind.Utc).AddTicks(4506) },
                    { 5, new DateTime(2026, 9, 17, 13, 21, 44, 826, DateTimeKind.Utc).AddTicks(4507), "Quality Issue", true, new DateTime(2026, 9, 17, 13, 21, 44, 826, DateTimeKind.Utc).AddTicks(4508) },
                    { 6, new DateTime(2026, 9, 17, 13, 21, 44, 826, DateTimeKind.Utc).AddTicks(4509), "Other", true, new DateTime(2026, 9, 17, 13, 21, 44, 826, DateTimeKind.Utc).AddTicks(4509) }
                });
            */
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "return_reasons",
                keyColumn: "id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "return_reasons",
                keyColumn: "id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "return_reasons",
                keyColumn: "id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "return_reasons",
                keyColumn: "id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "return_reasons",
                keyColumn: "id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "return_reasons",
                keyColumn: "id",
                keyValue: 6);
        }
    }
}
