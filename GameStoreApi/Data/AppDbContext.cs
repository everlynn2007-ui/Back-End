using Microsoft.EntityFrameworkCore;
using GameStoreApi.Models;

namespace GameStoreApi.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Player> Players { get; set; }
    public DbSet<Item> Items { get; set; }
    public DbSet<Inventory> Inventories { get; set; }
    public DbSet<Purchase> Purchases { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Player>().HasIndex(p => p.Username).IsUnique();
        modelBuilder.Entity<Item>().HasIndex(i => i.ItemName).IsUnique();
        modelBuilder.Entity<Inventory>().HasKey(i => new { i.PlayerId, i.ItemId });
        
        modelBuilder.Entity<Player>().ToTable(t => t.HasCheckConstraint("CK_Player_Gold", "Gold >= 0"));
        modelBuilder.Entity<Item>().ToTable(t => t.HasCheckConstraint("CK_Item_Price", "Price >= 0"));
        modelBuilder.Entity<Item>().ToTable(t => t.HasCheckConstraint("CK_Item_Stock", "Stock >= 0"));
        modelBuilder.Entity<Inventory>().ToTable(t => t.HasCheckConstraint("CK_Inventory_Quantity", "Quantity >= 0"));
    }
}
