using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace InventoryDispatch.API.Migrations
{
    /// <inheritdoc />
    public partial class AddProductSkuReferenceId : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "reference_id",
                table: "product_skus",
                type: "character varying(20)",
                maxLength: 20,
                nullable: true);

            migrationBuilder.UpdateData(
                table: "return_reasons",
                keyColumn: "id",
                keyValue: 1,
                columns: new[] { "created_at", "updated_at" },
                values: new object[] { new DateTime(2026, 9, 19, 11, 34, 26, 190, DateTimeKind.Utc).AddTicks(1975), new DateTime(2026, 9, 19, 11, 34, 26, 190, DateTimeKind.Utc).AddTicks(1979) });

            migrationBuilder.UpdateData(
                table: "return_reasons",
                keyColumn: "id",
                keyValue: 2,
                columns: new[] { "created_at", "updated_at" },
                values: new object[] { new DateTime(2026, 9, 19, 11, 34, 26, 190, DateTimeKind.Utc).AddTicks(1980), new DateTime(2026, 9, 19, 11, 34, 26, 190, DateTimeKind.Utc).AddTicks(1981) });

            migrationBuilder.UpdateData(
                table: "return_reasons",
                keyColumn: "id",
                keyValue: 3,
                columns: new[] { "created_at", "updated_at" },
                values: new object[] { new DateTime(2026, 9, 19, 11, 34, 26, 190, DateTimeKind.Utc).AddTicks(1982), new DateTime(2026, 9, 19, 11, 34, 26, 190, DateTimeKind.Utc).AddTicks(1982) });

            migrationBuilder.UpdateData(
                table: "return_reasons",
                keyColumn: "id",
                keyValue: 4,
                columns: new[] { "created_at", "updated_at" },
                values: new object[] { new DateTime(2026, 9, 19, 11, 34, 26, 190, DateTimeKind.Utc).AddTicks(1984), new DateTime(2026, 9, 19, 11, 34, 26, 190, DateTimeKind.Utc).AddTicks(1984) });

            migrationBuilder.UpdateData(
                table: "return_reasons",
                keyColumn: "id",
                keyValue: 5,
                columns: new[] { "created_at", "updated_at" },
                values: new object[] { new DateTime(2026, 9, 19, 11, 34, 26, 190, DateTimeKind.Utc).AddTicks(1985), new DateTime(2026, 9, 19, 11, 34, 26, 190, DateTimeKind.Utc).AddTicks(1985) });

            migrationBuilder.UpdateData(
                table: "return_reasons",
                keyColumn: "id",
                keyValue: 6,
                columns: new[] { "created_at", "updated_at" },
                values: new object[] { new DateTime(2026, 9, 19, 11, 34, 26, 190, DateTimeKind.Utc).AddTicks(1987), new DateTime(2026, 9, 19, 11, 34, 26, 190, DateTimeKind.Utc).AddTicks(1987) });

            // Backfill ReferenceId for existing ProductSku records
            migrationBuilder.Sql("UPDATE product_skus SET reference_id = 'SKU-' || LPAD(id::text, 6, '0') WHERE reference_id IS NULL;");

            migrationBuilder.CreateIndex(
                name: "IX_product_skus_reference_id",
                table: "product_skus",
                column: "reference_id",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_product_skus_reference_id",
                table: "product_skus");

            migrationBuilder.DropColumn(
                name: "reference_id",
                table: "product_skus");

            migrationBuilder.UpdateData(
                table: "return_reasons",
                keyColumn: "id",
                keyValue: 1,
                columns: new[] { "created_at", "updated_at" },
                values: new object[] { new DateTime(2026, 9, 17, 13, 21, 44, 826, DateTimeKind.Utc).AddTicks(4489), new DateTime(2026, 9, 17, 13, 21, 44, 826, DateTimeKind.Utc).AddTicks(4499) });

            migrationBuilder.UpdateData(
                table: "return_reasons",
                keyColumn: "id",
                keyValue: 2,
                columns: new[] { "created_at", "updated_at" },
                values: new object[] { new DateTime(2026, 9, 17, 13, 21, 44, 826, DateTimeKind.Utc).AddTicks(4502), new DateTime(2026, 9, 17, 13, 21, 44, 826, DateTimeKind.Utc).AddTicks(4503) });

            migrationBuilder.UpdateData(
                table: "return_reasons",
                keyColumn: "id",
                keyValue: 3,
                columns: new[] { "created_at", "updated_at" },
                values: new object[] { new DateTime(2026, 9, 17, 13, 21, 44, 826, DateTimeKind.Utc).AddTicks(4504), new DateTime(2026, 9, 17, 13, 21, 44, 826, DateTimeKind.Utc).AddTicks(4504) });

            migrationBuilder.UpdateData(
                table: "return_reasons",
                keyColumn: "id",
                keyValue: 4,
                columns: new[] { "created_at", "updated_at" },
                values: new object[] { new DateTime(2026, 9, 17, 13, 21, 44, 826, DateTimeKind.Utc).AddTicks(4505), new DateTime(2026, 9, 17, 13, 21, 44, 826, DateTimeKind.Utc).AddTicks(4506) });

            migrationBuilder.UpdateData(
                table: "return_reasons",
                keyColumn: "id",
                keyValue: 5,
                columns: new[] { "created_at", "updated_at" },
                values: new object[] { new DateTime(2026, 9, 17, 13, 21, 44, 826, DateTimeKind.Utc).AddTicks(4507), new DateTime(2026, 9, 17, 13, 21, 44, 826, DateTimeKind.Utc).AddTicks(4508) });

            migrationBuilder.UpdateData(
                table: "return_reasons",
                keyColumn: "id",
                keyValue: 6,
                columns: new[] { "created_at", "updated_at" },
                values: new object[] { new DateTime(2026, 9, 17, 13, 21, 44, 826, DateTimeKind.Utc).AddTicks(4509), new DateTime(2026, 9, 17, 13, 21, 44, 826, DateTimeKind.Utc).AddTicks(4509) });
        }
    }
}
