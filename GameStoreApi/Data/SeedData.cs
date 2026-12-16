using GameStoreApi.Data;
using GameStoreApi.Models;
using Microsoft.EntityFrameworkCore;
using BCrypt.Net;

namespace GameStoreApi.Data;

public static class SeedData
{
    public static void Initialize(AppDbContext context)
    {
        context.Database.Migrate();

        if (context.Players.Any()) return;

        var admin = new Player { Username = "admin", DisplayName = "Admin", PasswordHash = BCrypt.Net.BCrypt.HashPassword("Abc@123"), Gold = 0, Role = "Admin", IsLocked = false };
        context.Players.Add(admin);

        var players = new List<Player>();
        for (int i = 1; i <= 5; i++)
        {
            players.Add(new Player { Username = $"player{i}", DisplayName = $"Player {i}", PasswordHash = BCrypt.Net.BCrypt.HashPassword("Abc@123"), Gold = 1000, Role = "Player", IsLocked = false });
        }
        context.Players.AddRange(players);

        var items = new List<Item>
        {
            new Item { ItemName = "Sword", Type = "Weapon", Price = 100, Stock = 10, IsActive = true },
            new Item { ItemName = "Bow", Type = "Weapon", Price = 150, Stock = 5, IsActive = true },
            new Item { ItemName = "Dagger", Type = "Weapon", Price = 80, Stock = 0, IsActive = true },
            new Item { ItemName = "Shield", Type = "Armor", Price = 200, Stock = 10, IsActive = true },
            new Item { ItemName = "Helmet", Type = "Armor", Price = 120, Stock = 10, IsActive = true },
            new Item { ItemName = "Armor", Type = "Armor", Price = 300, Stock = 10, IsActive = false },
            new Item { ItemName = "Health Potion", Type = "Potion", Price = 50, Stock = 20, IsActive = true },
            new Item { ItemName = "Mana Potion", Type = "Potion", Price = 151, Stock = 20, IsActive = true }
        };
        context.Items.AddRange(items);
        context.SaveChanges();

        context.Inventories.AddRange(
            new Inventory { PlayerId = players[0].PlayerId, ItemId = items[0].ItemId, Quantity = 2 },
            new Inventory { PlayerId = players[1].PlayerId, ItemId = items[1].ItemId, Quantity = 1 }
        );
        context.Purchases.AddRange(
            new Purchase { PlayerId = players[0].PlayerId, ItemId = items[0].ItemId, Quantity = 2, UnitPrice = 100, TotalPrice = 200, CreatedAt = DateTime.Now },
            new Purchase { PlayerId = players[1].PlayerId, ItemId = items[1].ItemId, Quantity = 1, UnitPrice = 150, TotalPrice = 150, CreatedAt = DateTime.Now }
        );
        context.SaveChanges();
    }
}
