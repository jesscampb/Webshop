using Microsoft.EntityFrameworkCore;
using Webshop.Core.Entities;

namespace Webshop.Infrastructure;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }

    public DbSet<Product> Products => Set<Product>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();
    public DbSet<DiscountCode> DiscountCodes => Set<DiscountCode>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Product>(entity =>
        {
            entity.Property(p => p.Name)
                .IsRequired()
                .HasMaxLength(200);
            entity.Property(p => p.Price)
                .HasPrecision(18, 2);
        });

        modelBuilder.Entity<Order>(entity =>
        {
            entity.Property(o => o.Total)
                .HasPrecision(18, 2);
            entity.Property(o => o.Subtotal)
                .HasPrecision(18, 2);
            entity.Property(o => o.DiscountAmount)
                .HasPrecision(18, 2);
            entity.Property(o => o.CreatedAtUtc)
                .HasDefaultValueSql("GETUTCDATE()");
        });

        modelBuilder.Entity<DiscountCode>(entity =>
        {
            entity.Property(dc => dc.Code)
                .IsRequired()
                .HasMaxLength(50);
            entity.HasIndex(dc => dc.Code)
                .IsUnique();
            entity.Property(dc => dc.DiscountPercent)
                .HasPrecision(5, 2);
            entity.Property(dc => dc.DiscountFixedAmount)
                .HasPrecision(18, 2);
        });

        modelBuilder.Entity<OrderItem>(entity =>
        {
            entity.Property(oi => oi.UnitPrice)
                .HasPrecision(18, 2);
            entity.Property(oi => oi.LineTotal)
                .HasPrecision(18, 2);

            entity.HasOne(oi => oi.Order)
                .WithMany(o => o.Items)
                .HasForeignKey(oi => oi.OrderId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(oi => oi.Product)
                .WithMany(p => p.OrderItems)
                .HasForeignKey(oi => oi.ProductId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}


