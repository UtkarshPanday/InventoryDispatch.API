using InventoryDispatch.API.Models.Inventory;
using InventoryDispatch.API.Models.Master;
using InventoryDispatch.API.Models.Orders;
using InventoryDispatch.API.Models.Returns;
using InventoryDispatch.API.Models.Users;
using Microsoft.EntityFrameworkCore;

namespace InventoryDispatch.API.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(
            DbContextOptions<ApplicationDbContext> options
        ) : base(options)
        {
        }

        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<ProductSku> ProductSkus { get; set; }

        public DbSet<Inventory> Inventories { get; set; }
        public DbSet<PackagingInventory> PackagingInventories { get; set; }
        public DbSet<PackagingChannelReservation> PackagingChannelReservations { get; set; }
        public DbSet<ChannelSkuMapping> ChannelSkuMappings { get; set; }
        public DbSet<StockMovement> StockMovements { get; set; }

        public DbSet<Role> Roles { get; set; }
        public DbSet<User> Users { get; set; }

        public DbSet<Warehouse> Warehouses { get; set; }
        public DbSet<Channel> Channels { get; set; }

        public DbSet<ReturnReason> ReturnReasons { get; set; }
        public DbSet<Return> Returns { get; set; }

        // =========================================================
        // ORDERS
        // =========================================================

        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }
        public DbSet<OrderItemReservation> OrderItemReservations { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // =========================================================
            // WAREHOUSE -> CHANNEL
            // =========================================================

            modelBuilder.Entity<Warehouse>()
                .HasMany(w => w.Channels)
                .WithOne(c => c.Warehouse)
                .HasForeignKey(c => c.WarehouseId)
                .IsRequired();

            // =========================================================
            // WAREHOUSE -> USERS
            // =========================================================

            modelBuilder.Entity<Warehouse>()
                .HasMany(w => w.Users)
                .WithOne(u => u.Warehouse)
                .HasForeignKey(u => u.WarehouseId)
                .IsRequired(false);

            // =========================================================
            // WAREHOUSE -> INVENTORY
            // =========================================================

            modelBuilder.Entity<Warehouse>()
                .HasMany(w => w.Inventories)
                .WithOne(i => i.Warehouse)
                .HasForeignKey(i => i.WarehouseId)
                .IsRequired(false);

            // One SKU can have one physical inventory
            // record per warehouse.
            modelBuilder.Entity<Inventory>()
                .HasIndex(i => new
                {
                    i.SkuId,
                    i.WarehouseId
                })
                .IsUnique();

            // =========================================================
            // WAREHOUSE -> PACKAGING INVENTORY
            // =========================================================

            modelBuilder.Entity<Warehouse>()
                .HasMany(w => w.PackagingInventories)
                .WithOne(pi => pi.Warehouse)
                .HasForeignKey(pi => pi.WarehouseId)
                .IsRequired();

            // One SKU can have one physical packaging
            // inventory record per warehouse.
            modelBuilder.Entity<PackagingInventory>()
                .HasIndex(pi => new
                {
                    pi.SkuId,
                    pi.WarehouseId
                })
                .IsUnique();

            // =========================================================
            // WAREHOUSE -> STOCK MOVEMENTS
            // =========================================================

            modelBuilder.Entity<Warehouse>()
                .HasMany(w => w.StockMovements)
                .WithOne(sm => sm.Warehouse)
                .HasForeignKey(sm => sm.WarehouseId)
                .IsRequired(false);

            // =========================================================
            // CHANNEL -> STOCK MOVEMENTS
            // =========================================================

            modelBuilder.Entity<Channel>()
                .HasMany(c => c.StockMovements)
                .WithOne(sm => sm.Channel)
                .HasForeignKey(sm => sm.ChannelId)
                .IsRequired(false);

            // =========================================================
            // RETURNS
            // =========================================================

            // Return -> Product SKU
            modelBuilder.Entity<Return>()
                .HasOne(x => x.ProductSku)
                .WithMany()
                .HasForeignKey(x => x.SkuId)
                .OnDelete(DeleteBehavior.Restrict);

            // Return -> Warehouse
            modelBuilder.Entity<Return>()
                .HasOne(x => x.Warehouse)
                .WithMany()
                .HasForeignKey(x => x.WarehouseId)
                .OnDelete(DeleteBehavior.Restrict);

            // Return -> Channel
            modelBuilder.Entity<Return>()
                .HasOne(x => x.Channel)
                .WithMany()
                .HasForeignKey(x => x.ChannelId)
                .OnDelete(DeleteBehavior.Restrict);

            // Return -> Return Reason
            modelBuilder.Entity<Return>()
                .HasOne(x => x.ReturnReason)
                .WithMany()
                .HasForeignKey(x => x.ReturnReasonId)
                .OnDelete(DeleteBehavior.Restrict);

            // =========================================================
            // PACKAGING CHANNEL RESERVATION
            // =========================================================

            modelBuilder.Entity<PackagingChannelReservation>()
                .HasOne(x => x.ProductSku)
                .WithMany()
                .HasForeignKey(x => x.SkuId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<PackagingChannelReservation>()
                .HasOne(x => x.Warehouse)
                .WithMany()
                .HasForeignKey(x => x.WarehouseId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<PackagingChannelReservation>()
                .HasOne(x => x.Channel)
                .WithMany()
                .HasForeignKey(x => x.ChannelId)
                .OnDelete(DeleteBehavior.Restrict);

            // One SKU + Warehouse + Channel
            // can have only one reservation record.
            modelBuilder.Entity<PackagingChannelReservation>()
                .HasIndex(x => new
                {
                    x.SkuId,
                    x.WarehouseId,
                    x.ChannelId
                })
                .IsUnique();

            // =========================================================
            // CHANNEL SKU MAPPING
            // =========================================================

            modelBuilder.Entity<ChannelSkuMapping>()
                .HasOne(x => x.ProductSku)
                .WithMany()
                .HasForeignKey(x => x.SkuId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<ChannelSkuMapping>()
                .HasOne(x => x.Warehouse)
                .WithMany()
                .HasForeignKey(x => x.WarehouseId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<ChannelSkuMapping>()
                .HasOne(x => x.Channel)
                .WithMany()
                .HasForeignKey(x => x.ChannelId)
                .OnDelete(DeleteBehavior.Restrict);

            // Active mapping unique index: SkuId + WarehouseId + ChannelId where status = true
            modelBuilder.Entity<ChannelSkuMapping>()
                .HasIndex(x => new
                {
                    x.SkuId,
                    x.WarehouseId,
                    x.ChannelId
                })
                .IsUnique()
                .HasFilter("\"status\" = true");

            // =========================================================
            // PRODUCT -> PRODUCT CODE UNIQUE INDEX
            // =========================================================

            modelBuilder.Entity<Product>()
                .HasIndex(x => x.ProductCode)
                .IsUnique();

            // =========================================================
            // PRODUCT SKU -> SKU CODE & REFERENCE ID UNIQUE INDEXES
            // =========================================================

            modelBuilder.Entity<ProductSku>()
                .HasIndex(x => x.SkuCode)
                .IsUnique();

            modelBuilder.Entity<ProductSku>()
                .HasIndex(x => x.ReferenceId)
                .IsUnique();

            // =========================================================
            // ORDERS
            // =========================================================

            // Order -> Warehouse
            modelBuilder.Entity<Order>()
                .HasOne(x => x.Warehouse)
                .WithMany()
                .HasForeignKey(x => x.WarehouseId)
                .OnDelete(DeleteBehavior.Restrict);

            // Order -> Channel
            modelBuilder.Entity<Order>()
                .HasOne(x => x.Channel)
                .WithMany()
                .HasForeignKey(x => x.ChannelId)
                .OnDelete(DeleteBehavior.Restrict);

            // Order number must be unique.
            modelBuilder.Entity<Order>()
                .HasIndex(x => x.OrderNumber)
                .IsUnique();

            // =========================================================
            // ORDER -> ORDER ITEMS
            // =========================================================

            // One Order can have many OrderItems.
            modelBuilder.Entity<Order>()
                .HasMany(x => x.OrderItems)
                .WithOne(x => x.Order)
                .HasForeignKey(x => x.OrderId)
                .OnDelete(DeleteBehavior.Cascade);

            // OrderItem -> Product SKU
            modelBuilder.Entity<OrderItem>()
                .HasOne(x => x.ProductSku)
                .WithMany()
                .HasForeignKey(x => x.SkuId)
                .OnDelete(DeleteBehavior.Restrict);

            // Quantity must be greater than zero.
            modelBuilder.Entity<OrderItem>()
                .ToTable("order_items", table =>
                {
                    table.HasCheckConstraint(
                        "CK_order_items_quantity_positive",
                        "\"quantity\" > 0");
                });

            // Unit price cannot be negative.
            modelBuilder.Entity<OrderItem>()
                .ToTable("order_items", table =>
                {
                    table.HasCheckConstraint(
                        "CK_order_items_unit_price_non_negative",
                        "\"unit_price\" >= 0");
                });

            // =========================================================
            // ORDER ITEM RESERVATIONS
            // =========================================================

            // OrderItemReservation -> OrderItem
            modelBuilder.Entity<OrderItemReservation>()
                .HasOne(x => x.OrderItem)
                .WithMany()
                .HasForeignKey(x => x.OrderItemId)
                .OnDelete(DeleteBehavior.Cascade);

            // OrderItemReservation -> Product SKU
            modelBuilder.Entity<OrderItemReservation>()
                .HasOne(x => x.ProductSku)
                .WithMany()
                .HasForeignKey(x => x.SkuId)
                .OnDelete(DeleteBehavior.Restrict);

            // OrderItemReservation -> Warehouse
            modelBuilder.Entity<OrderItemReservation>()
                .HasOne(x => x.Warehouse)
                .WithMany()
                .HasForeignKey(x => x.WarehouseId)
                .OnDelete(DeleteBehavior.Restrict);

            // OrderItemReservation -> Channel
            modelBuilder.Entity<OrderItemReservation>()
                .HasOne(x => x.Channel)
                .WithMany()
                .HasForeignKey(x => x.ChannelId)
                .OnDelete(DeleteBehavior.Restrict);

            // One reservation record per OrderItem.
            modelBuilder.Entity<OrderItemReservation>()
                .HasIndex(x => x.OrderItemId)
                .IsUnique();

            // =========================================================
            // SEED DATA - RETURN REASONS
            // =========================================================

            modelBuilder.Entity<ReturnReason>().HasData(
                new ReturnReason { Id = 1, ReasonName = "Damaged Product", Status = true, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
                new ReturnReason { Id = 2, ReasonName = "Wrong Product", Status = true, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
                new ReturnReason { Id = 3, ReasonName = "Customer Return", Status = true, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
                new ReturnReason { Id = 4, ReasonName = "Expired Product", Status = true, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
                new ReturnReason { Id = 5, ReasonName = "Quality Issue", Status = true, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
                new ReturnReason { Id = 6, ReasonName = "Other", Status = true, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow }
            );
        }
    }
}