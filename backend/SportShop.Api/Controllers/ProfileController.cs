using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using SportShop.Api.Data;
using SportShop.Api.Dtos;
using SportShop.Api.Models;

namespace SportShop.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/profile")]
public class ProfileController(AppDbContext db) : ControllerBase
{
    private int UserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpGet]
    public async Task<ActionResult<object>> Get()
    {
        var u = await db.Users.FindAsync(UserId);
        if (u is null) return NotFound();
        return new { u.Id, u.Email, u.FirstName, u.LastName, u.Phone, Role = u.Role.ToString(), u.CreatedAt };
    }

    [HttpPut]
    public async Task<IActionResult> Update([FromBody] UpdateProfileDto dto)
    {
        var u = await db.Users.FindAsync(UserId);
        if (u is null) return NotFound();
        u.FirstName = dto.FirstName; u.LastName = dto.LastName; u.Phone = dto.Phone;
        await db.SaveChangesAsync();
        return NoContent();
    }

    [HttpPost("change-password")]
    public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordDto dto)
    {
        var u = await db.Users.FindAsync(UserId);
        if (u is null) return NotFound();
        if (!BCrypt.Net.BCrypt.Verify(dto.OldPassword, u.PasswordHash)) return BadRequest(new { message = "Невірний старий пароль" });
        u.PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.NewPassword);
        await db.SaveChangesAsync();
        return NoContent();
    }
}

public record UpdateProfileDto(string FirstName, string LastName, string Phone);
public record ChangePasswordDto(string OldPassword, string NewPassword);
