using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace InventoryDispatch.API.Migrations
{
    /// <inheritdoc />
    public partial class AddWarehouseAndChannelSupport : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // ============================================================
            // 1. CREATE NEW WAREHOUSES TABLE
            // ============================================================

            migrationBuilder.CreateTable(
                name: "warehouses",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation(
                            "Npgsql:ValueGenerationStrategy",
                            NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),

                    name = table.Column<string>(
                        type: "character varying(100)",
                        maxLength: 100,
                        nullable: false),

                    code = table.Column<string>(
                        type: "character varying(50)",
                        maxLength: 50,
                        nullable: false),

                    status = table.Column<bool>(
                        type: "boolean",
                        nullable: false),

                    created_at = table.Column<DateTime>(
                        type: "timestamp with time zone",
                        nullable: false),

                    updated_at = table.Column<DateTime>(
                        type: "timestamp with time zone",
                        nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_warehouses", x => x.id);
                });

            // ============================================================
            // 2. CREATE NEW CHANNELS TABLE
            // ============================================================

            migrationBuilder.CreateTable(
                name: "channels",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation(
                            "Npgsql:ValueGenerationStrategy",
                            NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),

                    warehouse_id = table.Column<int>(
                        type: "integer",
                        nullable: false),

                    name = table.Column<string>(
                        type: "character varying(100)",
                        maxLength: 100,
                        nullable: false),

                    code = table.Column<string>(
                        type: "character varying(50)",
                        maxLength: 50,
                        nullable: false),

                    status = table.Column<bool>(
                        type: "boolean",
                        nullable: false),

                    created_at = table.Column<DateTime>(
                        type: "timestamp with time zone",
                        nullable: false),

                    updated_at = table.Column<DateTime>(
                        type: "timestamp with time zone",
                        nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_channels", x => x.id);

                    table.ForeignKey(
                        name: "FK_channels_warehouses_warehouse_id",
                        column: x => x.warehouse_id,
                        principalTable: "warehouses",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            // ============================================================
            // 3. ADD WAREHOUSE_ID TO EXISTING USERS TABLE
            // ============================================================

            migrationBuilder.AddColumn<int>(
                name: "warehouse_id",
                table: "users",
                type: "integer",
                nullable: true);

            // ============================================================
            // 4. ADD WAREHOUSE_ID TO EXISTING INVENTORY TABLE
            // ============================================================

            migrationBuilder.AddColumn<int>(
                name: "warehouse_id",
                table: "inventory",
                type: "integer",
                nullable: true);

            // ============================================================
            // 5. ADD WAREHOUSE_ID + CHANNEL_ID TO EXISTING
            //    PACKAGING INVENTORY TABLE
            // ============================================================

            migrationBuilder.AddColumn<int>(
                name: "warehouse_id",
                table: "packaging_inventory",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "channel_id",
                table: "packaging_inventory",
                type: "integer",
                nullable: true);

            // ============================================================
            // 6. ADD WAREHOUSE_ID + CHANNEL_ID TO EXISTING
            //    STOCK MOVEMENTS TABLE
            // ============================================================

            migrationBuilder.AddColumn<int>(
                name: "warehouse_id",
                table: "stock_movements",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "channel_id",
                table: "stock_movements",
                type: "integer",
                nullable: true);

            // ============================================================
            // 7. INDEXES FOR NEW FOREIGN KEYS
            // ============================================================

            migrationBuilder.CreateIndex(
                name: "IX_channels_warehouse_id",
                table: "channels",
                column: "warehouse_id");

            migrationBuilder.CreateIndex(
                name: "IX_users_warehouse_id",
                table: "users",
                column: "warehouse_id");

            migrationBuilder.CreateIndex(
                name: "IX_inventory_warehouse_id",
                table: "inventory",
                column: "warehouse_id");

            migrationBuilder.CreateIndex(
                name: "IX_packaging_inventory_warehouse_id",
                table: "packaging_inventory",
                column: "warehouse_id");

            migrationBuilder.CreateIndex(
                name: "IX_packaging_inventory_channel_id",
                table: "packaging_inventory",
                column: "channel_id");

            migrationBuilder.CreateIndex(
                name: "IX_stock_movements_warehouse_id",
                table: "stock_movements",
                column: "warehouse_id");

            migrationBuilder.CreateIndex(
                name: "IX_stock_movements_channel_id",
                table: "stock_movements",
                column: "channel_id");

            // ============================================================
            // 8. FOREIGN KEY: USERS -> WAREHOUSES
            // ============================================================

            migrationBuilder.AddForeignKey(
                name: "FK_users_warehouses_warehouse_id",
                table: "users",
                column: "warehouse_id",
                principalTable: "warehouses",
                principalColumn: "id");

            // ============================================================
            // 9. FOREIGN KEY: INVENTORY -> WAREHOUSES
            // ============================================================

            migrationBuilder.AddForeignKey(
                name: "FK_inventory_warehouses_warehouse_id",
                table: "inventory",
                column: "warehouse_id",
                principalTable: "warehouses",
                principalColumn: "id");

            // ============================================================
            // 10. FOREIGN KEYS: PACKAGING INVENTORY
            // ============================================================

            migrationBuilder.AddForeignKey(
                name: "FK_packaging_inventory_warehouses_warehouse_id",
                table: "packaging_inventory",
                column: "warehouse_id",
                principalTable: "warehouses",
                principalColumn: "id");

            migrationBuilder.AddForeignKey(
                name: "FK_packaging_inventory_channels_channel_id",
                table: "packaging_inventory",
                column: "channel_id",
                principalTable: "channels",
                principalColumn: "id");

            // ============================================================
            // 11. FOREIGN KEYS: STOCK MOVEMENTS
            // ============================================================

            migrationBuilder.AddForeignKey(
                name: "FK_stock_movements_warehouses_warehouse_id",
                table: "stock_movements",
                column: "warehouse_id",
                principalTable: "warehouses",
                principalColumn: "id");

            migrationBuilder.AddForeignKey(
                name: "FK_stock_movements_channels_channel_id",
                table: "stock_movements",
                column: "channel_id",
                principalTable: "channels",
                principalColumn: "id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Remove StockMovement foreign keys/indexes
            migrationBuilder.DropForeignKey(
                name: "FK_stock_movements_channels_channel_id",
                table: "stock_movements");

            migrationBuilder.DropForeignKey(
                name: "FK_stock_movements_warehouses_warehouse_id",
                table: "stock_movements");

            migrationBuilder.DropIndex(
                name: "IX_stock_movements_channel_id",
                table: "stock_movements");

            migrationBuilder.DropIndex(
                name: "IX_stock_movements_warehouse_id",
                table: "stock_movements");

            // Remove PackagingInventory foreign keys/indexes
            migrationBuilder.DropForeignKey(
                name: "FK_packaging_inventory_channels_channel_id",
                table: "packaging_inventory");

            migrationBuilder.DropForeignKey(
                name: "FK_packaging_inventory_warehouses_warehouse_id",
                table: "packaging_inventory");

            migrationBuilder.DropIndex(
                name: "IX_packaging_inventory_channel_id",
                table: "packaging_inventory");

            migrationBuilder.DropIndex(
                name: "IX_packaging_inventory_warehouse_id",
                table: "packaging_inventory");

            // Remove Inventory foreign key/index
            migrationBuilder.DropForeignKey(
                name: "FK_inventory_warehouses_warehouse_id",
                table: "inventory");

            migrationBuilder.DropIndex(
                name: "IX_inventory_warehouse_id",
                table: "inventory");

            // Remove User foreign key/index
            migrationBuilder.DropForeignKey(
                name: "FK_users_warehouses_warehouse_id",
                table: "users");

            migrationBuilder.DropIndex(
                name: "IX_users_warehouse_id",
                table: "users");

            // Remove columns from existing tables
            migrationBuilder.DropColumn(
                name: "warehouse_id",
                table: "stock_movements");

            migrationBuilder.DropColumn(
                name: "channel_id",
                table: "stock_movements");

            migrationBuilder.DropColumn(
                name: "warehouse_id",
                table: "packaging_inventory");

            migrationBuilder.DropColumn(
                name: "channel_id",
                table: "packaging_inventory");

            migrationBuilder.DropColumn(
                name: "warehouse_id",
                table: "inventory");

            migrationBuilder.DropColumn(
                name: "warehouse_id",
                table: "users");

            // Drop only the NEW tables
            migrationBuilder.DropTable(
                name: "channels");

            migrationBuilder.DropTable(
                name: "warehouses");
        }
    }
}