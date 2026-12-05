using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SportShop.Api.Data;
using SportShop.Api.Dtos;
using SportShop.Api.Services;

namespace SportShop.Api.Controllers;

[ApiController, Authorize, Route("api/profile")]
public class ProfileController(AppDbContext db) : ControllerBase
{
    private int UserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpGet]
    public async Task<ActionResult<UserDto>> Get()
    {
        var user = await db.Users.FindAsync(UserId);
        if (user is null) return Unauthorized(new { message = "Користувача не знайдено" });
        return user.ToDto();
    }

    [HttpPut]
    public async Task<ActionResult<UserDto>> Update(UpdateProfileDto dto)
    {
        var user = await db.Users.FindAsync(UserId);
        if (user is null) return Unauthorized(new { message = "Користувача не знайдено" });
        user.FirstName = dto.FirstName.Trim();
        user.LastName = dto.LastName.Trim();
        user.Phone = dto.Phone.Trim();
        await db.SaveChangesAsync();
        return user.ToDto();
    }

    [HttpPost("change-password")]
    public async Task<IActionResult> ChangePassword(ChangePasswordDto dto)
    {
        var user = await db.Users.FindAsync(UserId);
        if (user is null) return Unauthorized(new { message = "Користувача не знайдено" });
        if (!BCrypt.Net.BCrypt.Verify(dto.CurrentPassword, user.PasswordHash))
            return BadRequest(new { message = "Поточний пароль введено невірно" });
        user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.NewPassword);
        await db.SaveChangesAsync();
        return NoContent();
    }
}
