using GameStoreApi.Data;
using GameStoreApi.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GameStoreApi.Controllers;

[ApiController]
[Route("api")]
public class PlayerController : BaseController
{
    private readonly AppDbContext _db;
    public PlayerController(AppDbContext db) => _db = db;

    [HttpGet("shop")]
    [Authorize(Roles = "Player")]
    public async Task<IActionResult> GetShop(string? name, string? type)
    {
        var items = _db.Items.Where(i => i.IsActive);
        if (!string.IsNullOrEmpty(name)) items = items.Where(i => i.ItemName.Contains(name));
        if (!string.IsNullOrEmpty(type)) items = items.Where(i => i.Type == type);
        
        return Ok(await items.OrderBy(i => i.Price).Select(i => new { i.ItemId, i.ItemName, i.Type, i.Price, i.Stock }).ToListAsync());
    }

    [HttpPost("shop/buy")]
    [Authorize(Roles = "Player")]
    public async Task<IActionResult> Buy([FromBody] DTOs.BuyItemDto dto)
    {
        using var transaction = await _db.Database.BeginTransactionAsync();
        try
        {
            var playerId = int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)!.Value);
            var player = await _db.Players.FindAsync(playerId);
            var item = await _db.Items.FirstOrDefaultAsync(i => i.ItemId == dto.ItemId && i.IsActive);

            if (item == null || item.Stock < dto.Quantity || player!.Gold < item.Price * dto.Quantity)
                return Error("Không đủ Gold hoặc Stock hoặc vật phẩm không tồn tại");

            player.Gold -= item.Price * dto.Quantity;
            item.Stock -= dto.Quantity;

            var inv = await _db.Inventories.FirstOrDefaultAsync(i => i.PlayerId == playerId && i.ItemId == dto.ItemId);
            if (inv == null) _db.Inventories.Add(new Inventory { PlayerId = playerId, ItemId = dto.ItemId, Quantity = dto.Quantity });
            else inv.Quantity += dto.Quantity;

            _db.Purchases.Add(new Purchase { PlayerId = playerId, ItemId = dto.ItemId, Quantity = dto.Quantity, UnitPrice = item.Price, TotalPrice = item.Price * dto.Quantity, CreatedAt = DateTime.Now });

            await _db.SaveChangesAsync();
            await transaction.CommitAsync();
            return Ok(new { gold = player.Gold, quantity = (inv?.Quantity ?? dto.Quantity) });
        }
        catch { return Error("Giao dịch thất bại"); }
    }

    [HttpGet("inventory")]
    [Authorize(Roles = "Player")]
    public async Task<IActionResult> GetInventory()
    {
        var playerId = int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)!.Value);
        return Ok(await _db.Inventories.Where(i => i.PlayerId == playerId)
            .OrderBy(i => i.Item.ItemName)
            .Select(i => new { i.ItemId, i.Item.ItemName, i.Item.Type, i.Quantity }).ToListAsync());
    }

    [HttpPost("inventory/sell")]
    [Authorize(Roles = "Player")]
    public async Task<IActionResult> Sell([FromBody] DTOs.SellItemDto dto)
    {
        using var transaction = await _db.Database.BeginTransactionAsync();
        try
        {
            var playerId = int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)!.Value);
            var inv = await _db.Inventories.Include(i => i.Item).FirstOrDefaultAsync(i => i.PlayerId == playerId && i.ItemId == dto.ItemId);
            if (inv == null || inv.Quantity < dto.Quantity) return Error("Số lượng không hợp lệ");

            var player = await _db.Players.FindAsync(playerId);
            int refund = (int)(inv.Item.Price * 0.5) * dto.Quantity;
            
            player!.Gold += refund;
            inv.Item.Stock += dto.Quantity;
            inv.Quantity -= dto.Quantity;

            if (inv.Quantity == 0) _db.Inventories.Remove(inv);
            
            await _db.SaveChangesAsync();
            await transaction.CommitAsync();
            return Ok(new { message = "Bán thành công" });
        }
        catch { return Error("Giao dịch thất bại"); }
    }

    [HttpGet("purchases")]
    [Authorize(Roles = "Player")]
    public async Task<IActionResult> GetPurchases()
    {
        var playerId = int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)!.Value);
        return Ok(await _db.Purchases.Where(p => p.PlayerId == playerId)
            .OrderByDescending(p => p.CreatedAt)
            .Select(p => new { p.Item.ItemName, p.Quantity, p.UnitPrice, p.TotalPrice, p.CreatedAt }).ToListAsync());
    }
}
