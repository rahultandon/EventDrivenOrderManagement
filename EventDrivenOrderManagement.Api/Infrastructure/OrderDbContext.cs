using EventDrivenOrderManagement.Api.Domain;
using EventDrivenOrderManagement.Api.Messaging;
using Microsoft.EntityFrameworkCore;

namespace EventDrivenOrderManagement.Api.Infrastructure;

public sealed class OrderDbContext(DbContextOptions<OrderDbContext> options) : DbContext(options)
{
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();
    public DbSet<OutboxMessage> OutboxMessages => Set<OutboxMessage>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Order>(entity =>
        {
            entity.ToTable("Orders");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Status).HasConversion<string>().HasMaxLength(40);
            entity.Property(x => x.CreatedAtUtc).HasPrecision(7);
            entity.Ignore(x => x.Total);
            entity.HasMany(x => x.Items)
                .WithOne()
                .HasForeignKey(x => x.OrderId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.Navigation(x => x.Items).UsePropertyAccessMode(PropertyAccessMode.Field);
        });

        modelBuilder.Entity<OrderItem>(entity =>
        {
            entity.ToTable("OrderItems");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Sku).HasMaxLength(64);
            entity.Property(x => x.UnitPrice).HasPrecision(18, 2);
            entity.HasIndex(x => x.OrderId);
        });

        modelBuilder.Entity<OutboxMessage>(entity =>
        {
            entity.ToTable("OutboxMessages");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Type).HasMaxLength(200);
            entity.Property(x => x.Payload).HasColumnType("nvarchar(max)");
            entity.Property(x => x.Error).HasColumnType("nvarchar(max)");
            entity.Property(x => x.OccurredAtUtc).HasPrecision(7);
            entity.Property(x => x.ProcessedAtUtc).HasPrecision(7);
            entity.HasIndex(x => new { x.ProcessedAtUtc, x.OccurredAtUtc });
        });
    }
}
