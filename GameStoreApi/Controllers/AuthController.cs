using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using BCrypt.Net;
using GameStoreApi.Data;
using GameStoreApi.DTOs;
using GameStoreApi.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace GameStoreApi.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : BaseController
{
    private readonly AppDbContext _db;
    private readonly IConfiguration _config;

    public AuthController(AppDbContext db, IConfiguration config)
    {
        _db = db;
        _config = config;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterDto dto)
    {
        if (await _db.Players.AnyAsync(p => p.Username.ToLower() == dto.Username.ToLower()))
            return ConflictMessage("Username đã tồn tại");

        var player = new Player
        {
            Username = dto.Username,
            DisplayName = dto.DisplayName,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
            Gold = 1000,
            Role = "Player"
        };
        _db.Players.Add(player);
        await _db.SaveChangesAsync();
        return Ok(new { message = "Đăng ký thành công" });
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginDto dto)
    {
        var player = await _db.Players.FirstOrDefaultAsync(p => p.Username.ToLower() == dto.Username.ToLower());
        if (player == null || !BCrypt.Net.BCrypt.Verify(dto.Password, player.PasswordHash))
            return Unauthorized(new { message = "Sai tài khoản hoặc mật khẩu" });
        if (player.IsLocked)
            return StatusCode(403, new { message = "Tài khoản đã bị khóa" });

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, player.PlayerId.ToString()),
            new Claim(ClaimTypes.Name, player.Username),
            new Claim(ClaimTypes.Role, player.Role),
            new Claim("ver", player.TokenVersion.ToString())
        };

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]!));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var token = new JwtSecurityToken(
            issuer: _config["Jwt:Issuer"],
            audience: _config["Jwt:Audience"],
            claims: claims,
            expires: DateTime.Now.AddMinutes(int.Parse(_config["Jwt:ExpireMinutes"]!)),
            signingCredentials: creds
        );

        Response.Cookies.Append("AuthToken", new JwtSecurityTokenHandler().WriteToken(token), new CookieOptions 
        { 
            HttpOnly = true, 
            SameSite = SameSiteMode.Lax,
            Expires = token.ValidTo 
        });

        return Ok(new { message = "Đăng nhập thành công", username = player.Username, role = player.Role });
    }

    [HttpGet("me")]
    [Authorize]
    public async Task<IActionResult> Me()
    {
        var id = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
        var player = await _db.Players.Include(p => p.Inventories).FirstOrDefaultAsync(p => p.PlayerId == id);
        return Ok(new
        {
            player!.Username,
            player.DisplayName,
            player.Gold,
            player.Role,
            TotalItems = player.Inventories.Sum(i => i.Quantity)
        });
    }

    [HttpPost("change-password")]
    [Authorize]
    public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordDto dto)
    {
        var id = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
        var player = await _db.Players.FindAsync(id);
        if (!BCrypt.Net.BCrypt.Verify(dto.CurrentPassword, player!.PasswordHash))
            return Error("Sai mật khẩu hiện tại");
        if (dto.NewPassword == dto.CurrentPassword)
            return Error("Mật khẩu mới không được trùng mật khẩu cũ");

        player.PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.NewPassword);
        player.TokenVersion++;
        await _db.SaveChangesAsync();
        Response.Cookies.Delete("AuthToken");
        return Ok(new { message = "Đổi mật khẩu thành công" });
    }

    [HttpPost("logout")]
    [Authorize]
    public async Task<IActionResult> Logout()
    {
        var id = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
        var player = await _db.Players.FindAsync(id);
        player!.TokenVersion++;
        await _db.SaveChangesAsync();
        Response.Cookies.Delete("AuthToken");
        return Ok(new { message = "Đăng xuất thành công" });
    }
}
