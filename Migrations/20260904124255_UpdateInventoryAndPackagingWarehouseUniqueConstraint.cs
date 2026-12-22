using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace InventoryDispatch.API.Migrations
{
    /// <inheritdoc />
    public partial class UpdateInventoryAndPackagingWarehouseUniqueConstraint : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // ============================================================
            // 1. REMOVE OLD INVENTORY UNIQUE CONSTRAINT
            // ============================================================
            // Old rule:
            // One SKU could exist only once in the entire inventory table.
            //
            // New rule:
            // Same SKU can exist in multiple warehouses.
            // ============================================================

            migrationBuilder.DropUniqueConstraint(
                name: "inventory_sku_id_key",
                table: "inventory");


            // ============================================================
            // 2. REMOVE OLD PACKAGING INVENTORY UNIQUE CONSTRAINT
            // ============================================================
            // Old rule:
            // One SKU could exist only once in packaging inventory.
            //
            // New rule:
            // Same SKU can exist in multiple warehouses.
            // ============================================================

            migrationBuilder.DropUniqueConstraint(
                name: "packaging_inventory_sku_id_key",
                table: "packaging_inventory");


            // ============================================================
            // 3. CREATE NEW INVENTORY UNIQUE INDEX
            // ============================================================
            // Unique combination:
            // SKU + Warehouse
            //
            // Example:
            // SKU 1 + Warehouse 1 -> allowed
            // SKU 1 + Warehouse 2 -> allowed
            // SKU 1 + Warehouse 1 -> duplicate, not allowed
            // ============================================================

            migrationBuilder.CreateIndex(
                name: "IX_inventory_sku_id_warehouse_id",
                table: "inventory",
                columns: new[] { "sku_id", "warehouse_id" },
                unique: true);


            // ============================================================
            // 4. CREATE NEW PACKAGING INVENTORY UNIQUE INDEX
            // ============================================================
            // Unique combination:
            // SKU + Warehouse
            //
            // Physical packaging stock belongs to warehouse,
            // not to an individual sales channel.
            // ============================================================

            migrationBuilder.CreateIndex(
                name: "IX_packaging_inventory_sku_id_warehouse_id",
                table: "packaging_inventory",
                columns: new[] { "sku_id", "warehouse_id" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // ============================================================
            // 1. REMOVE NEW PACKAGING INVENTORY UNIQUE INDEX
            // ============================================================

            migrationBuilder.DropIndex(
                name: "IX_packaging_inventory_sku_id_warehouse_id",
                table: "packaging_inventory");


            // ============================================================
            // 2. REMOVE NEW INVENTORY UNIQUE INDEX
            // ============================================================

            migrationBuilder.DropIndex(
                name: "IX_inventory_sku_id_warehouse_id",
                table: "inventory");


            // ============================================================
            // 3. RESTORE OLD PACKAGING INVENTORY UNIQUE CONSTRAINT
            // ============================================================

            migrationBuilder.AddUniqueConstraint(
                name: "packaging_inventory_sku_id_key",
                table: "packaging_inventory",
                column: "sku_id");


            // ============================================================
            // 4. RESTORE OLD INVENTORY UNIQUE CONSTRAINT
            // ============================================================

            migrationBuilder.AddUniqueConstraint(
                name: "inventory_sku_id_key",
                table: "inventory",
                column: "sku_id");
        }
    }
}