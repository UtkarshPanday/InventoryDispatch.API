using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace InventoryDispatch.API.Migrations
{
    /// <inheritdoc />
    public partial class UpdatePackagingInventoryStructure : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Remove old Channel foreign key.
            // Physical packaging inventory is now maintained at
            // SKU + Warehouse level, not SKU + Warehouse + Channel level.
            migrationBuilder.DropForeignKey(
                name: "FK_packaging_inventory_channels_channel_id",
                table: "packaging_inventory");

            // Remove old Channel index.
            migrationBuilder.DropIndex(
                name: "IX_packaging_inventory_channel_id",
                table: "packaging_inventory");

            // Remove old Channel column.
            migrationBuilder.DropColumn(
                name: "channel_id",
                table: "packaging_inventory");

            // Add common physical label stock.
            migrationBuilder.AddColumn<int>(
                name: "label_stock",
                table: "packaging_inventory",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            // Add common physical label reserved quantity.
            migrationBuilder.AddColumn<int>(
                name: "label_reserved",
                table: "packaging_inventory",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            // Warehouse is now mandatory for packaging inventory.
            // Existing records already have warehouse_id = 2.
            migrationBuilder.AlterColumn<int>(
                name: "warehouse_id",
                table: "packaging_inventory",
                type: "integer",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Restore warehouse_id as optional.
            migrationBuilder.AlterColumn<int>(
                name: "warehouse_id",
                table: "packaging_inventory",
                type: "integer",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer");

            // Remove the new common label columns.
            migrationBuilder.DropColumn(
                name: "label_stock",
                table: "packaging_inventory");

            migrationBuilder.DropColumn(
                name: "label_reserved",
                table: "packaging_inventory");

            // Restore the old channel column.
            migrationBuilder.AddColumn<int>(
                name: "channel_id",
                table: "packaging_inventory",
                type: "integer",
                nullable: true);

            // Restore the old channel index.
            migrationBuilder.CreateIndex(
                name: "IX_packaging_inventory_channel_id",
                table: "packaging_inventory",
                column: "channel_id");

            // Restore the old Channel foreign key.
            migrationBuilder.AddForeignKey(
                name: "FK_packaging_inventory_channels_channel_id",
                table: "packaging_inventory",
                column: "channel_id",
                principalTable: "channels",
                principalColumn: "id");

            // Restore the existing Warehouse foreign key.
            migrationBuilder.AddForeignKey(
                name: "FK_packaging_inventory_warehouses_warehouse_id",
                table: "packaging_inventory",
                column: "warehouse_id",
                principalTable: "warehouses",
                principalColumn: "id");
        }
    }
}