using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace InventoryDispatch.API.Migrations
{
    /// <inheritdoc />
    public partial class AddChannelSkuMapping : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "channel_sku_mappings",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    sku_id = table.Column<int>(type: "integer", nullable: false),
                    warehouse_id = table.Column<int>(type: "integer", nullable: false),
                    channel_id = table.Column<int>(type: "integer", nullable: false),
                    status = table.Column<bool>(type: "boolean", nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_channel_sku_mappings", x => x.id);
                    table.ForeignKey(
                        name: "FK_channel_sku_mappings_channels_channel_id",
                        column: x => x.channel_id,
                        principalTable: "channels",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_channel_sku_mappings_product_skus_sku_id",
                        column: x => x.sku_id,
                        principalTable: "product_skus",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_channel_sku_mappings_warehouses_warehouse_id",
                        column: x => x.warehouse_id,
                        principalTable: "warehouses",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.UpdateData(
                table: "return_reasons",
                keyColumn: "id",
                keyValue: 1,
                columns: new[] { "created_at", "updated_at" },
                values: new object[] { new DateTime(2026, 9, 24, 7, 22, 27, 992, DateTimeKind.Utc).AddTicks(675), new DateTime(2026, 9, 24, 7, 22, 27, 992, DateTimeKind.Utc).AddTicks(678) });

            migrationBuilder.UpdateData(
                table: "return_reasons",
                keyColumn: "id",
                keyValue: 2,
                columns: new[] { "created_at", "updated_at" },
                values: new object[] { new DateTime(2026, 9, 24, 7, 22, 27, 992, DateTimeKind.Utc).AddTicks(680), new DateTime(2026, 9, 24, 7, 22, 27, 992, DateTimeKind.Utc).AddTicks(680) });

            migrationBuilder.UpdateData(
                table: "return_reasons",
                keyColumn: "id",
                keyValue: 3,
                columns: new[] { "created_at", "updated_at" },
                values: new object[] { new DateTime(2026, 9, 24, 7, 22, 27, 992, DateTimeKind.Utc).AddTicks(681), new DateTime(2026, 9, 24, 7, 22, 27, 992, DateTimeKind.Utc).AddTicks(682) });

            migrationBuilder.UpdateData(
                table: "return_reasons",
                keyColumn: "id",
                keyValue: 4,
                columns: new[] { "created_at", "updated_at" },
                values: new object[] { new DateTime(2026, 9, 24, 7, 22, 27, 992, DateTimeKind.Utc).AddTicks(683), new DateTime(2026, 9, 24, 7, 22, 27, 992, DateTimeKind.Utc).AddTicks(683) });

            migrationBuilder.UpdateData(
                table: "return_reasons",
                keyColumn: "id",
                keyValue: 5,
                columns: new[] { "created_at", "updated_at" },
                values: new object[] { new DateTime(2026, 9, 24, 7, 22, 27, 992, DateTimeKind.Utc).AddTicks(684), new DateTime(2026, 9, 24, 7, 22, 27, 992, DateTimeKind.Utc).AddTicks(685) });

            migrationBuilder.UpdateData(
                table: "return_reasons",
                keyColumn: "id",
                keyValue: 6,
                columns: new[] { "created_at", "updated_at" },
                values: new object[] { new DateTime(2026, 9, 24, 7, 22, 27, 992, DateTimeKind.Utc).AddTicks(686), new DateTime(2026, 9, 24, 7, 22, 27, 992, DateTimeKind.Utc).AddTicks(686) });

            migrationBuilder.CreateIndex(
                name: "IX_channel_sku_mappings_channel_id",
                table: "channel_sku_mappings",
                column: "channel_id");

            migrationBuilder.CreateIndex(
                name: "IX_channel_sku_mappings_sku_id_warehouse_id_channel_id",
                table: "channel_sku_mappings",
                columns: new[] { "sku_id", "warehouse_id", "channel_id" },
                unique: true,
                filter: "\"status\" = true");

            migrationBuilder.CreateIndex(
                name: "IX_channel_sku_mappings_warehouse_id",
                table: "channel_sku_mappings",
                column: "warehouse_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "channel_sku_mappings");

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
        }
    }
}
