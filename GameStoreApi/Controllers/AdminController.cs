using GameStoreApi.Data;
using GameStoreApi.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GameStoreApi.Controllers;

[ApiController]
[Route("api/admin")]
[Authorize(Roles = "Admin")]
public class AdminController : BaseController
{
    private readonly AppDbContext _db;
    public AdminController(AppDbContext db) => _db = db;

    [HttpGet("items")]
    public async Task<IActionResult> GetItems(string? name)
    {
        var items = _db.Items.AsQueryable();
        if (!string.IsNullOrEmpty(name)) items = items.Where(i => i.ItemName.Contains(name));
        return Ok(await items.Select(i => new { i.ItemId, i.ItemName, i.Type, i.Price, i.Stock, i.IsActive }).ToListAsync());
    }

    [HttpPost("items")]
    public async Task<IActionResult> CreateItem([FromBody] DTOs.CreateItemDto dto)
    {
        if (await _db.Items.AnyAsync(i => i.ItemName.ToLower() == dto.ItemName.ToLower()))
            return ConflictMessage("Tên vật phẩm đã tồn tại");
        
        var item = new Item { ItemName = dto.ItemName, Type = dto.Type, Price = dto.Price, Stock = dto.Stock, IsActive = true };
        _db.Items.Add(item);
        await _db.SaveChangesAsync();
        return Ok(new { message = "Thêm thành công" });
    }

    [HttpPut("items/{id}")]
    public async Task<IActionResult> UpdateItem(int id, [FromBody] DTOs.UpdateItemDto dto)
    {
        var item = await _db.Items.FindAsync(id);
        if (item == null) return NotFoundMessage("Không tìm thấy vật phẩm");
        
        item.Price = dto.Price;
        item.Stock = dto.Stock;
        item.IsActive = dto.IsActive;
        await _db.SaveChangesAsync();
        return Ok(new { message = "Cập nhật thành công" });
    }

    [HttpDelete("items/{id}")]
    public async Task<IActionResult> DeleteItem(int id)
    {
        var item = await _db.Items.Include(i => i.Purchases).Include(i => i.Inventories).FirstOrDefaultAsync(i => i.ItemId == id);
        if (item == null) return NotFoundMessage("Không tìm thấy vật phẩm");
        if (item.Purchases.Any() || item.Inventories.Any()) return ConflictMessage("Không thể xóa vật phẩm đã có lịch sử hoặc đang được giữ");
        
        _db.Items.Remove(item);
        await _db.SaveChangesAsync();
        return Ok(new { message = "Xóa thành công" });
    }

    [HttpGet("players")]
    public async Task<IActionResult> GetPlayers(string? username)
    {
        var players = _db.Players.Where(p => p.Role == "Player");
        if (!string.IsNullOrEmpty(username)) players = players.Where(p => p.Username.Contains(username));
        return Ok(await players.Select(p => new { p.PlayerId, p.Username, p.DisplayName, p.Gold, p.IsLocked }).ToListAsync());
    }

    [HttpPut("players/{id}/lock")]
    public async Task<IActionResult> ToggleLock(int id, [FromBody] DTOs.LockPlayerDto dto)
    {
        var player = await _db.Players.FindAsync(id);
        if (player == null || player.Role == "Admin") return Error("Không thể khóa Admin hoặc người chơi không tồn tại");
        
        player.IsLocked = dto.IsLocked;
        await _db.SaveChangesAsync();
        return Ok(new { message = "Cập nhật trạng thái thành công" });
    }
}
