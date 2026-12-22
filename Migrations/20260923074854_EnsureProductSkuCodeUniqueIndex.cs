using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace InventoryDispatch.API.Migrations
{
    /// <inheritdoc />
    public partial class EnsureProductSkuCodeUniqueIndex : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "return_reasons",
                keyColumn: "id",
                keyValue: 1,
                columns: new[] { "created_at", "updated_at" },
                values: new object[] { new DateTime(2026, 9, 23, 7, 48, 53, 35, DateTimeKind.Utc).AddTicks(7600), new DateTime(2026, 9, 23, 7, 48, 53, 35, DateTimeKind.Utc).AddTicks(7620) });

            migrationBuilder.UpdateData(
                table: "return_reasons",
                keyColumn: "id",
                keyValue: 2,
                columns: new[] { "created_at", "updated_at" },
                values: new object[] { new DateTime(2026, 9, 23, 7, 48, 53, 35, DateTimeKind.Utc).AddTicks(7621), new DateTime(2026, 9, 23, 7, 48, 53, 35, DateTimeKind.Utc).AddTicks(7622) });

            migrationBuilder.UpdateData(
                table: "return_reasons",
                keyColumn: "id",
                keyValue: 3,
                columns: new[] { "created_at", "updated_at" },
                values: new object[] { new DateTime(2026, 9, 23, 7, 48, 53, 35, DateTimeKind.Utc).AddTicks(7623), new DateTime(2026, 9, 23, 7, 48, 53, 35, DateTimeKind.Utc).AddTicks(7624) });

            migrationBuilder.UpdateData(
                table: "return_reasons",
                keyColumn: "id",
                keyValue: 4,
                columns: new[] { "created_at", "updated_at" },
                values: new object[] { new DateTime(2026, 9, 23, 7, 48, 53, 35, DateTimeKind.Utc).AddTicks(7625), new DateTime(2026, 9, 23, 7, 48, 53, 35, DateTimeKind.Utc).AddTicks(7626) });

            migrationBuilder.UpdateData(
                table: "return_reasons",
                keyColumn: "id",
                keyValue: 5,
                columns: new[] { "created_at", "updated_at" },
                values: new object[] { new DateTime(2026, 9, 23, 7, 48, 53, 35, DateTimeKind.Utc).AddTicks(7627), new DateTime(2026, 9, 23, 7, 48, 53, 35, DateTimeKind.Utc).AddTicks(7628) });

            migrationBuilder.UpdateData(
                table: "return_reasons",
                keyColumn: "id",
                keyValue: 6,
                columns: new[] { "created_at", "updated_at" },
                values: new object[] { new DateTime(2026, 9, 23, 7, 48, 53, 35, DateTimeKind.Utc).AddTicks(7629), new DateTime(2026, 9, 23, 7, 48, 53, 35, DateTimeKind.Utc).AddTicks(7629) });

            migrationBuilder.CreateIndex(
                name: "IX_product_skus_sku_code",
                table: "product_skus",
                column: "sku_code",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_product_skus_sku_code",
                table: "product_skus");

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
        }
    }
}
