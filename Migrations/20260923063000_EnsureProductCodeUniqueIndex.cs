using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace InventoryDispatch.API.Migrations
{
    /// <inheritdoc />
    public partial class EnsureProductCodeUniqueIndex : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "return_reasons",
                keyColumn: "id",
                keyValue: 1,
                columns: new[] { "created_at", "updated_at" },
                values: new object[] { new DateTime(2026, 9, 23, 6, 29, 59, 891, DateTimeKind.Utc).AddTicks(7820), new DateTime(2026, 9, 23, 6, 29, 59, 891, DateTimeKind.Utc).AddTicks(7822) });

            migrationBuilder.UpdateData(
                table: "return_reasons",
                keyColumn: "id",
                keyValue: 2,
                columns: new[] { "created_at", "updated_at" },
                values: new object[] { new DateTime(2026, 9, 23, 6, 29, 59, 891, DateTimeKind.Utc).AddTicks(7829), new DateTime(2026, 9, 23, 6, 29, 59, 891, DateTimeKind.Utc).AddTicks(7830) });

            migrationBuilder.UpdateData(
                table: "return_reasons",
                keyColumn: "id",
                keyValue: 3,
                columns: new[] { "created_at", "updated_at" },
                values: new object[] { new DateTime(2026, 9, 23, 6, 29, 59, 891, DateTimeKind.Utc).AddTicks(7831), new DateTime(2026, 9, 23, 6, 29, 59, 891, DateTimeKind.Utc).AddTicks(7832) });

            migrationBuilder.UpdateData(
                table: "return_reasons",
                keyColumn: "id",
                keyValue: 4,
                columns: new[] { "created_at", "updated_at" },
                values: new object[] { new DateTime(2026, 9, 23, 6, 29, 59, 891, DateTimeKind.Utc).AddTicks(7833), new DateTime(2026, 9, 23, 6, 29, 59, 891, DateTimeKind.Utc).AddTicks(7834) });

            migrationBuilder.UpdateData(
                table: "return_reasons",
                keyColumn: "id",
                keyValue: 5,
                columns: new[] { "created_at", "updated_at" },
                values: new object[] { new DateTime(2026, 9, 23, 6, 29, 59, 891, DateTimeKind.Utc).AddTicks(7836), new DateTime(2026, 9, 23, 6, 29, 59, 891, DateTimeKind.Utc).AddTicks(7837) });

            migrationBuilder.UpdateData(
                table: "return_reasons",
                keyColumn: "id",
                keyValue: 6,
                columns: new[] { "created_at", "updated_at" },
                values: new object[] { new DateTime(2026, 9, 23, 6, 29, 59, 891, DateTimeKind.Utc).AddTicks(7838), new DateTime(2026, 9, 23, 6, 29, 59, 891, DateTimeKind.Utc).AddTicks(7838) });

            migrationBuilder.CreateIndex(
                name: "IX_products_product_code",
                table: "products",
                column: "product_code",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_products_product_code",
                table: "products");

            migrationBuilder.UpdateData(
                table: "return_reasons",
                keyColumn: "id",
                keyValue: 1,
                columns: new[] { "created_at", "updated_at" },
                values: new object[] { new DateTime(2026, 9, 19, 11, 59, 9, 385, DateTimeKind.Utc).AddTicks(3412), new DateTime(2026, 9, 19, 11, 59, 9, 385, DateTimeKind.Utc).AddTicks(3415) });

            migrationBuilder.UpdateData(
                table: "return_reasons",
                keyColumn: "id",
                keyValue: 2,
                columns: new[] { "created_at", "updated_at" },
                values: new object[] { new DateTime(2026, 9, 19, 11, 59, 9, 385, DateTimeKind.Utc).AddTicks(3417), new DateTime(2026, 9, 19, 11, 59, 9, 385, DateTimeKind.Utc).AddTicks(3417) });

            migrationBuilder.UpdateData(
                table: "return_reasons",
                keyColumn: "id",
                keyValue: 3,
                columns: new[] { "created_at", "updated_at" },
                values: new object[] { new DateTime(2026, 9, 19, 11, 59, 9, 385, DateTimeKind.Utc).AddTicks(3418), new DateTime(2026, 9, 19, 11, 59, 9, 385, DateTimeKind.Utc).AddTicks(3419) });

            migrationBuilder.UpdateData(
                table: "return_reasons",
                keyColumn: "id",
                keyValue: 4,
                columns: new[] { "created_at", "updated_at" },
                values: new object[] { new DateTime(2026, 9, 19, 11, 59, 9, 385, DateTimeKind.Utc).AddTicks(3419), new DateTime(2026, 9, 19, 11, 59, 9, 385, DateTimeKind.Utc).AddTicks(3420) });

            migrationBuilder.UpdateData(
                table: "return_reasons",
                keyColumn: "id",
                keyValue: 5,
                columns: new[] { "created_at", "updated_at" },
                values: new object[] { new DateTime(2026, 9, 19, 11, 59, 9, 385, DateTimeKind.Utc).AddTicks(3421), new DateTime(2026, 9, 19, 11, 59, 9, 385, DateTimeKind.Utc).AddTicks(3421) });

            migrationBuilder.UpdateData(
                table: "return_reasons",
                keyColumn: "id",
                keyValue: 6,
                columns: new[] { "created_at", "updated_at" },
                values: new object[] { new DateTime(2026, 9, 19, 11, 59, 9, 385, DateTimeKind.Utc).AddTicks(3422), new DateTime(2026, 9, 19, 11, 59, 9, 385, DateTimeKind.Utc).AddTicks(3422) });
        }
    }
}
