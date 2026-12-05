using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SportShop.Api.Data;
using SportShop.Api.Dtos;
using SportShop.Api.Services;

namespace SportShop.Api.Controllers;

[ApiController, Route("api/products")]
public class ProductsController(AppDbContext db) : ControllerBase
{
    // GET /api/products?search=&category=1&category=2&brand=Nike&size=42&minPrice=&maxPrice=&sort=price_asc&page=1
    [HttpGet]
    public async Task<PagedResult<ProductDto>> List([FromQuery] ProductQuery q)
    {
        var query = db.Products.AsNoTracking().Include(p => p.Category).AsQueryable();

        if (!string.IsNullOrWhiteSpace(q.Search))
        {
            var s = q.Search.Trim();
            query = query.Where(p => p.Name.Contains(s) || p.Brand.Contains(s) || p.Description.Contains(s));
        }
        if (q.Category is { Length: > 0 }) query = query.Where(p => q.Category.Contains(p.CategoryId));
        if (q.Brand is { Length: > 0 }) query = query.Where(p => q.Brand.Contains(p.Brand));
        if (!string.IsNullOrWhiteSpace(q.Size))
        {
            var size = "," + q.Size.Trim() + ",";
            query = query.Where(p => ("," + p.Sizes + ",").Contains(size));
        }
        if (q.MinPrice is not null) query = query.Where(p => p.Price >= q.MinPrice);
        if (q.MaxPrice is not null) query = query.Where(p => p.Price <= q.MaxPrice);

        query = q.Sort switch
        {
            "price_asc" => query.OrderBy(p => p.Price),
            "price_desc" => query.OrderByDescending(p => p.Price),
            "new" => query.OrderByDescending(p => p.Id),
            "rating" => query.OrderByDescending(p => p.Rating),
            _ => query.OrderByDescending(p => p.IsPopular).ThenByDescending(p => p.ReviewsCount)
        };

        var page = Math.Max(q.Page, 1);
        var size2 = Math.Clamp(q.PageSize, 1, 48);
        var total = await query.CountAsync();
        var items = await query.Skip((page - 1) * size2).Take(size2).ToListAsync();
        return new PagedResult<ProductDto>(items.Select(p => p.ToDto()).ToList(), total, page, size2);
    }

    [HttpGet("popular")]
    public async Task<List<ProductDto>> Popular()
    {
        var items = await db.Products.AsNoTracking().Include(p => p.Category)
            .Where(p => p.IsPopular).OrderByDescending(p => p.ReviewsCount).Take(8).ToListAsync();
        return items.Select(p => p.ToDto()).ToList();
    }

    [HttpGet("brands")]
    public async Task<List<string>> Brands() =>
        await db.Products.AsNoTracking().Select(p => p.Brand).Distinct().OrderBy(b => b).ToListAsync();

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ProductDto>> Get(int id)
    {
        var p = await db.Products.AsNoTracking().Include(x => x.Category).FirstOrDefaultAsync(x => x.Id == id);
        if (p is null) return NotFound(new { message = "Товар не знайдено" });
        return p.ToDto();
    }
}
