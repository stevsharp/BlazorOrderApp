using BlazorOrderApp.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace BlazorOrderApp.Infrastructure.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Order>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.OrderNumber).IsRequired().HasMaxLength(50);
            entity.Property(e => e.CustomerName).IsRequired().HasMaxLength(150);
            entity.Property(e => e.CustomerEmail).IsRequired().HasMaxLength(200);
            entity.Property(e => e.Status).HasConversion<string>();
            entity.Property(e => e.Notes).HasMaxLength(500);
            entity.Ignore(e => e.TotalAmount);

            entity.HasMany(e => e.Items)
                  .WithOne(e => e.Order)
                  .HasForeignKey(e => e.OrderId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<OrderItem>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.ProductName).IsRequired().HasMaxLength(200);
            entity.Property(e => e.ProductCode).HasMaxLength(50);
            entity.Property(e => e.UnitPrice).HasPrecision(18, 2);
            entity.Property(e => e.Discount).HasPrecision(18, 2);
            entity.Ignore(e => e.TotalPrice);
        });

        // Seed data — dates must be fixed constants, never DateTime.UtcNow
        modelBuilder.Entity<Order>().HasData(
            new Order { Id = 1, OrderNumber = "ORD-0001", CustomerName = "Alice Müller",  CustomerEmail = "alice@example.com", OrderDate = new DateTime(2025, 3, 1,  10, 0, 0, DateTimeKind.Utc), Status = OrderStatus.Delivered },
            new Order { Id = 2, OrderNumber = "ORD-0002", CustomerName = "Bob Weber",     CustomerEmail = "bob@example.com",   OrderDate = new DateTime(2025, 3, 10, 14, 0, 0, DateTimeKind.Utc), Status = OrderStatus.Processing },
            new Order { Id = 3, OrderNumber = "ORD-0003", CustomerName = "Clara Meier",   CustomerEmail = "clara@example.com", OrderDate = new DateTime(2025, 3, 20,  9, 0, 0, DateTimeKind.Utc), Status = OrderStatus.Pending }
        );

        modelBuilder.Entity<OrderItem>().HasData(
            new OrderItem { Id = 1, OrderId = 1, ProductName = "Laptop Pro 15", ProductCode = "LP-15", Quantity = 1, UnitPrice = 1299.99m },
            new OrderItem { Id = 2, OrderId = 1, ProductName = "Wireless Mouse", ProductCode = "WM-01", Quantity = 2, UnitPrice = 29.99m },
            new OrderItem { Id = 3, OrderId = 2, ProductName = "Mechanical Keyboard", ProductCode = "MK-10", Quantity = 1, UnitPrice = 149.99m },
            new OrderItem { Id = 4, OrderId = 2, ProductName = "USB-C Hub", ProductCode = "UC-HUB", Quantity = 1, UnitPrice = 49.99m },
            new OrderItem { Id = 5, OrderId = 3, ProductName = "Monitor 27\"", ProductCode = "MON-27", Quantity = 2, UnitPrice = 399.99m }
        );
    }
}
