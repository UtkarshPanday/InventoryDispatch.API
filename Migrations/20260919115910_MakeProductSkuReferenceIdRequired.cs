using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace InventoryDispatch.API.Migrations
{
    /// <inheritdoc />
    public partial class MakeProductSkuReferenceIdRequired : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "reference_id",
                table: "product_skus",
                type: "character varying(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "character varying(20)",
                oldMaxLength: 20,
                oldNullable: true);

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

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "reference_id",
                table: "product_skus",
                type: "character varying(20)",
                maxLength: 20,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(20)",
                oldMaxLength: 20);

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
        }
    }
}
