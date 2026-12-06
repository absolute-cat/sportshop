using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SportShop.Api.Data;
using SportShop.Api.Dtos;
using SportShop.Api.Models;

namespace SportShop.Api.Controllers;

[ApiController]
[Route("api/products")]
public class ProductsController(AppDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<object>> GetAll(
        [FromQuery] string? search, [FromQuery] int? category, [FromQuery] int? brand,
        [FromQuery] decimal? minPrice, [FromQuery] decimal? maxPrice, [FromQuery] bool? inStock,
        [FromQuery] double? minRating, [FromQuery] string? sort, [FromQuery] int page = 1, [FromQuery] int pageSize = 12)
    {
        var q = db.Products.Include(p => p.Brand).Include(p => p.Category).Include(p => p.Images).Include(p => p.Variants).AsQueryable();
        q = q.Where(p => p.Status == ProductStatus.Published);
        if (!string.IsNullOrWhiteSpace(search)) q = q.Where(p => p.Name.Contains(search) || p.Description.Contains(search));
        if (category.HasValue) q = q.Where(p => p.CategoryId == category.Value);
        if (brand.HasValue) q = q.Where(p => p.BrandId == brand.Value);
        if (minPrice.HasValue) q = q.Where(p => p.Price >= minPrice.Value);
        if (maxPrice.HasValue) q = q.Where(p => p.Price <= maxPrice.Value);
        if (inStock == true) q = q.Where(p => p.Variants.Any(v => v.Stock > 0) || p.Variants.Count == 0);
        if (minRating.HasValue) q = q.Where(p => p.Rating >= minRating.Value);

        q = sort switch
        {
            "price_asc" => q.OrderBy(p => p.Price),
            "price_desc" => q.OrderByDescending(p => p.Price),
            "rating" => q.OrderByDescending(p => p.Rating),
            "newest" => q.OrderByDescending(p => p.CreatedAt),
            "popular" => q.OrderByDescending(p => p.IsPopular).ThenByDescending(p => p.ReviewsCount),
            _ => q.OrderByDescending(p => p.CreatedAt)
        };

        var total = await q.CountAsync();
        var items = await q.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
        var dtos = items.Select(p => new ProductListDto(
            p.Id, p.Name, p.Brand?.Name, p.CategoryId, p.Category?.Name ?? "", p.Price, p.SalePrice, p.Rating, p.ReviewsCount,
            p.IsPopular, p.IsNew, p.IsHit, p.Images.OrderBy(i => i.SortOrder).FirstOrDefault()?.Url,
            p.Variants.Sum(v => v.Stock))).ToList();
        return Ok(new { total, page, pageSize, items = dtos });
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ProductDto>> Get(int id)
    {
        var p = await db.Products
            .Include(p => p.Brand).Include(p => p.Category).Include(p => p.Images)
            .Include(p => p.Variants).ThenInclude(v => v.Attributes).ThenInclude(a => a.AttributeDefinition)
            .Include(p => p.Variants).ThenInclude(v => v.Attributes).ThenInclude(a => a.AttributeValue)
            .Include(p => p.Attributes).ThenInclude(a => a.AttributeDefinition)
            .Include(p => p.Attributes).ThenInclude(a => a.AttributeValue)
            .FirstOrDefaultAsync(p => p.Id == id);
        if (p is null) return NotFound();
        return ToDto(p);
    }

    [HttpGet("popular")]
    public async Task<ActionResult<List<ProductListDto>>> Popular() =>
        await ListFiltered(p => p.IsPopular);

    [HttpGet("new")]
    public async Task<ActionResult<List<ProductListDto>>> New() =>
        await ListFiltered(p => p.IsNew);

    [HttpGet("hits")]
    public async Task<ActionResult<List<ProductListDto>>> Hits() =>
        await ListFiltered(p => p.IsHit);

    [HttpGet("sale")]
    public async Task<ActionResult<List<ProductListDto>>> Sale() =>
        await ListFiltered(p => p.SalePrice.HasValue);

    private async Task<ActionResult<List<ProductListDto>>> ListFiltered(System.Linq.Expressions.Expression<Func<Product, bool>> pred)
    {
        var items = await db.Products.Where(pred).Where(p => p.Status == ProductStatus.Published)
            .Include(p => p.Brand).Include(p => p.Category).Include(p => p.Images).Include(p => p.Variants)
            .OrderByDescending(p => p.CreatedAt).Take(12).ToListAsync();
        return items.Select(p => new ProductListDto(p.Id, p.Name, p.Brand?.Name, p.CategoryId, p.Category?.Name ?? "", p.Price, p.SalePrice, p.Rating, p.ReviewsCount, p.IsPopular, p.IsNew, p.IsHit, p.Images.OrderBy(i => i.SortOrder).FirstOrDefault()?.Url, p.Variants.Sum(v => v.Stock))).ToList();
    }

    private static ProductDto ToDto(Product p) => new(
        p.Id, p.Name, p.Description, p.BrandId, p.Brand?.Name, p.CategoryId, p.Category?.Name ?? "", p.SellerId, p.Status.ToString(), p.RejectionReason,
        p.Price, p.SalePrice, p.Rating, p.ReviewsCount, p.IsPopular, p.IsNew, p.IsHit, p.CreatedAt,
        p.Images.OrderBy(i => i.SortOrder).Select(i => new ProductImageDto(i.Id, i.Url, i.SortOrder)).ToList(),
        p.Variants.Select(v => new ProductVariantDto(v.Id, v.Sku, v.Price, v.SalePrice, v.Stock, v.IsActive,
            v.Attributes.Select(a => new VariantAttributeDto(a.AttributeDefinitionId, a.AttributeDefinition?.Name ?? "", a.AttributeValueId, a.AttributeValue?.Value ?? "")).ToList())).ToList(),
        p.Attributes.Select(a => new ProductAttributeDto(a.AttributeDefinitionId, a.AttributeDefinition?.Name ?? "", a.AttributeValueId, a.AttributeValue?.Value ?? "")).ToList());
}
