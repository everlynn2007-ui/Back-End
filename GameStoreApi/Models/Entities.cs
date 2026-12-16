using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GameStoreApi.Models;

public class Player
{
    [Key]
    public int PlayerId { get; set; }
    [Required, StringLength(20)]
    public string Username { get; set; } = null!;
    [Required, StringLength(50)]
    public string DisplayName { get; set; } = null!;
    [Required, StringLength(255)]
    public string PasswordHash { get; set; } = null!;
    public int Gold { get; set; }
    [Required, StringLength(10)]
    public string Role { get; set; } = "Player";
    public bool IsLocked { get; set; }
    public int TokenVersion { get; set; }
    public ICollection<Inventory> Inventories { get; set; } = new List<Inventory>();
    public ICollection<Purchase> Purchases { get; set; } = new List<Purchase>();
}

public class Item
{
    [Key]
    public int ItemId { get; set; }
    [Required, StringLength(50)]
    public string ItemName { get; set; } = null!;
    [Required, StringLength(10)]
    public string Type { get; set; } = null!;
    public int Price { get; set; }
    public int Stock { get; set; }
    public bool IsActive { get; set; }
    public ICollection<Inventory> Inventories { get; set; } = new List<Inventory>();
    public ICollection<Purchase> Purchases { get; set; } = new List<Purchase>();
}

public class Inventory
{
    public int PlayerId { get; set; }
    public Player Player { get; set; } = null!;
    public int ItemId { get; set; }
    public Item Item { get; set; } = null!;
    public int Quantity { get; set; }
}

public class Purchase
{
    [Key]
    public int PurchaseId { get; set; }
    public int PlayerId { get; set; }
    public Player Player { get; set; } = null!;
    public int ItemId { get; set; }
    public Item Item { get; set; } = null!;
    public int Quantity { get; set; }
    public int UnitPrice { get; set; }
    public int TotalPrice { get; set; }
    public DateTime CreatedAt { get; set; }
}
