using Microsoft.EntityFrameworkCore;
using ThreeHAutoWMS.Models;

namespace ThreeHAutoWMS.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();
    public DbSet<Supplier> Suppliers => Set<Supplier>();
    public DbSet<InventoryItem> InventoryItems => Set<InventoryItem>();
    public DbSet<WarehouseTransaction> Transactions => Set<WarehouseTransaction>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<User>(entity =>
        {
            entity.ToTable("Users");
            entity.HasIndex(u => u.Username).IsUnique();
        });

        modelBuilder.Entity<Supplier>(entity =>
        {
            entity.ToTable("Suppliers");
        });

        modelBuilder.Entity<InventoryItem>(entity =>
        {
            entity.ToTable("Inventory");
            entity.HasIndex(i => i.Code);
            entity.HasIndex(i => i.Category);
            entity.HasIndex(i => i.Zone);
        });

        modelBuilder.Entity<WarehouseTransaction>(entity =>
        {
            entity.ToTable("Transactions");
            entity.HasIndex(t => t.Type);
            entity.HasIndex(t => t.CreatedAt);
            entity.HasOne(t => t.Product)
                  .WithMany(i => i.Transactions)
                  .HasForeignKey(t => t.ProductId)
                  .OnDelete(DeleteBehavior.Cascade);
        });
    }
}

