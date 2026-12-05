using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SportShop.Api.Data;
using SportShop.Api.Dtos;
using SportShop.Api.Models;
using SportShop.Api.Services;

namespace SportShop.Api.Controllers;

[ApiController, Authorize(Roles = "Admin"), Route("api/admin")]
public class AdminController(AppDbContext db) : ControllerBase
{
    // ---------- Товари ----------
    private static void Apply(Product p, ProductSaveDto d)
    {
        p.Name = d.Name.Trim();
        p.Brand = d.Brand.Trim();
        p.Description = d.Description.Trim();
        p.Price = d.Price;
        p.Stock = d.Stock;
        p.Image = string.IsNullOrWhiteSpace(d.Image) ? "📦" : d.Image.Trim();
        p.Sizes = string.Join(",", Mappers.SplitList(d.Sizes));
        p.Colors = string.Join(",", Mappers.SplitList(d.Colors));
        p.Characteristics = d.Characteristics.Trim();
        p.IsPopular = d.IsPopular;
        p.CategoryId = d.CategoryId;
    }

    [HttpPost("products")]
    public async Task<ActionResult<ProductDto>> CreateProduct(ProductSaveDto dto)
    {
        if (!await db.Categories.AnyAsync(c => c.Id == dto.CategoryId))
            return BadRequest(new { message = "Категорію не знайдено" });
        var p = new Product { Rating = 0, ReviewsCount = 0 };
        Apply(p, dto);
        db.Products.Add(p);
        await db.SaveChangesAsync();
        await db.Entry(p).Reference(x => x.Category).LoadAsync();
        return p.ToDto();
    }

    [HttpPut("products/{id:int}")]
    public async Task<ActionResult<ProductDto>> UpdateProduct(int id, ProductSaveDto dto)
    {
        var p = await db.Products.FindAsync(id);
        if (p is null) return NotFound(new { message = "Товар не знайдено" });
        if (!await db.Categories.AnyAsync(c => c.Id == dto.CategoryId))
            return BadRequest(new { message = "Категорію не знайдено" });
        Apply(p, dto);
        await db.SaveChangesAsync();
        await db.Entry(p).Reference(x => x.Category).LoadAsync();
        return p.ToDto();
    }

    [HttpDelete("products/{id:int}")]
    public async Task<IActionResult> DeleteProduct(int id)
    {
        var p = await db.Products.FindAsync(id);
        if (p is null) return NotFound(new { message = "Товар не знайдено" });
        db.Products.Remove(p); // у збережених замовленнях ProductId стане NULL, назва і ціна лишаються
        await db.SaveChangesAsync();
        return NoContent();
    }

    // ---------- Категорії ----------
    [HttpPost("categories")]
    public async Task<ActionResult<CategoryDto>> CreateCategory(CategorySaveDto dto)
    {
        var name = dto.Name.Trim();
        if (await db.Categories.AnyAsync(c => c.Name == name))
            return BadRequest(new { message = "Категорія з такою назвою вже існує" });
        var c = new Category { Name = name };
        db.Categories.Add(c);
        await db.SaveChangesAsync();
        return new CategoryDto(c.Id, c.Name, 0);
    }

    [HttpPut("categories/{id:int}")]
    public async Task<ActionResult<CategoryDto>> UpdateCategory(int id, CategorySaveDto dto)
    {
        var c = await db.Categories.FindAsync(id);
        if (c is null) return NotFound(new { message = "Категорію не знайдено" });
        var name = dto.Name.Trim();
        if (await db.Categories.AnyAsync(x => x.Name == name && x.Id != id))
            return BadRequest(new { message = "Категорія з такою назвою вже існує" });
        c.Name = name;
        await db.SaveChangesAsync();
        return new CategoryDto(c.Id, c.Name, await db.Products.CountAsync(p => p.CategoryId == id));
    }

    [HttpDelete("categories/{id:int}")]
    public async Task<IActionResult> DeleteCategory(int id)
    {
        var c = await db.Categories.FindAsync(id);
        if (c is null) return NotFound(new { message = "Категорію не знайдено" });
        if (await db.Products.AnyAsync(p => p.CategoryId == id))
            return BadRequest(new { message = "Неможливо видалити категорію, у якій є товари" });
        db.Categories.Remove(c);
        await db.SaveChangesAsync();
        return NoContent();
    }

    // ---------- Користувачі ----------
    [HttpGet("users")]
    public async Task<List<AdminUserDto>> Users() =>
        await db.Users.AsNoTracking().OrderByDescending(u => u.CreatedAt)
            .Select(u => new AdminUserDto(u.Id, u.Email, u.FirstName, u.LastName, u.Phone, u.Role, u.CreatedAt, u.Orders.Count))
            .ToListAsync();

    // ---------- Замовлення ----------
    [HttpGet("orders")]
    public async Task<List<OrderDto>> Orders([FromQuery] string? status)
    {
        var q = db.Orders.AsNoTracking().Include(o => o.Items).AsQueryable();
        if (Enum.TryParse<OrderStatus>(status, out var st)) q = q.Where(o => o.Status == st);
        var list = await q.OrderByDescending(o => o.CreatedAt).Take(200).ToListAsync();
        return list.Select(o => o.ToDto()).ToList();
    }

    [HttpPut("orders/{id:int}/status")]
    public async Task<ActionResult<OrderDto>> SetStatus(int id, StatusDto dto)
    {
        if (!Enum.TryParse<OrderStatus>(dto.Status, true, out var status) || !Enum.IsDefined(status))
            return BadRequest(new { message = "Невідомий статус" });
        var order = await db.Orders.Include(o => o.Items).FirstOrDefaultAsync(o => o.Id == id);
        if (order is null) return NotFound(new { message = "Замовлення не знайдено" });

        if (order.Status == OrderStatus.Cancelled && status != OrderStatus.Cancelled)
            return BadRequest(new { message = "Скасоване замовлення не можна відновити" });

        if (order.Status != OrderStatus.Cancelled && status == OrderStatus.Cancelled)
        {
            // повернення товарів на склад
            foreach (var item in order.Items.Where(i => i.ProductId != null))
            {
                var p = await db.Products.FindAsync(item.ProductId);
                if (p is not null) p.Stock += item.Quantity;
            }
        }
        order.Status = status;
        await db.SaveChangesAsync();
        return order.ToDto();
    }

    // ---------- Статистика ----------
    [HttpGet("stats")]
    public async Task<StatsDto> Stats()
    {
        var from = DateTime.UtcNow.Date.AddDays(-6);
        var recent = await db.Orders.AsNoTracking()
            .Where(o => o.CreatedAt >= from && o.Status != OrderStatus.Cancelled)
            .Select(o => new { o.CreatedAt, o.Total }).ToListAsync();

        var days = Enumerable.Range(0, 7).Select(i => from.AddDays(i)).Select(d => new DayStat(
            d.ToString("dd.MM"),
            recent.Count(r => r.CreatedAt.Date == d),
            recent.Where(r => r.CreatedAt.Date == d).Sum(r => r.Total))).ToList();

        var lastOrders = await db.Orders.AsNoTracking().Include(o => o.Items)
            .OrderByDescending(o => o.CreatedAt).Take(5).ToListAsync();

        return new StatsDto(
            await db.Orders.CountAsync(),
            await db.Orders.Where(o => o.Status != OrderStatus.Cancelled).SumAsync(o => o.Total),
            await db.Users.CountAsync(),
            await db.Products.CountAsync(),
            await db.OrderItems.Where(i => i.Order!.Status != OrderStatus.Cancelled).SumAsync(i => i.Quantity),
            days,
            lastOrders.Select(o => o.ToDto()).ToList());
    }
}
