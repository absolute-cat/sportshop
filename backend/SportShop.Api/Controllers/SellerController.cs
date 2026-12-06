using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using SportShop.Api.Data;
using SportShop.Api.Dtos;
using SportShop.Api.Models;

namespace SportShop.Api.Controllers;

[Authorize(Roles = "Seller,Admin")]
[ApiController]
[Route("api/seller")]
public class SellerController(AppDbContext db) : ControllerBase
{
    private int UserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
    private bool IsAdmin => User.IsInRole("Admin");

    [HttpGet("products")]
    public async Task<ActionResult<List<ProductListDto>>> MyProducts()
    {
        var q = db.Products.Include(p => p.Brand).Include(p => p.Category).Include(p => p.Images).Include(p => p.Variants).AsQueryable();
        if (!IsAdmin) q = q.Where(p => p.SellerId == UserId);
        var list = await q.OrderByDescending(p => p.CreatedAt).ToListAsync();
        return list.Select(p => new ProductListDto(p.Id, p.Name, p.Brand?.Name, p.CategoryId, p.Category?.Name ?? "", p.Price, p.SalePrice, p.Rating, p.ReviewsCount, p.IsPopular, p.IsNew, p.IsHit, p.Images.OrderBy(i => i.SortOrder).FirstOrDefault()?.Url, p.Variants.Sum(v => v.Stock))).ToList();
    }

    [HttpPost("products")]
    public async Task<IActionResult> Create(CreateProductDto dto)
    {
        var p = new Product
        {
            Name = dto.Name, Description = dto.Description, CategoryId = dto.CategoryId, BrandId = dto.BrandId,
            Price = dto.Price, SalePrice = dto.SalePrice, SellerId = UserId, Status = ProductStatus.Pending
        };
        int order = 0;
        foreach (var url in dto.Images) p.Images.Add(new ProductImage { Url = url, SortOrder = order++ });
        foreach (var a in dto.Attributes)
        {
            var ad = await db.AttributeDefinitions.FindAsync(a.AttributeDefinitionId);
            if (ad is null) continue;
            var av = await db.AttributeValues.FirstOrDefaultAsync(v => v.AttributeDefinitionId == a.AttributeDefinitionId && v.Value == a.Value);
            if (av is null) { av = new AttributeValue { AttributeDefinitionId = a.AttributeDefinitionId, Value = a.Value }; db.AttributeValues.Add(av); await db.SaveChangesAsync(); }
            p.Attributes.Add(new ProductAttribute { AttributeDefinitionId = a.AttributeDefinitionId, AttributeValueId = av.Id });
        }
        foreach (var v in dto.Variants)
        {
            var variant = new ProductVariant { Sku = v.Sku, Price = v.Price, SalePrice = v.SalePrice, Stock = v.Stock, IsActive = true };
            foreach (var a in v.Attributes)
            {
                var av = await db.AttributeValues.FirstOrDefaultAsync(x => x.AttributeDefinitionId == a.AttributeDefinitionId && x.Value == a.Value);
                if (av is null) { av = new AttributeValue { AttributeDefinitionId = a.AttributeDefinitionId, Value = a.Value }; db.AttributeValues.Add(av); await db.SaveChangesAsync(); }
                variant.Attributes.Add(new VariantAttribute { AttributeDefinitionId = a.AttributeDefinitionId, AttributeValueId = av.Id });
            }
            p.Variants.Add(variant);
        }
        db.Products.Add(p);
        await db.SaveChangesAsync();
        return Ok(new { p.Id });
    }

    [HttpPut("products/{id}")]
    public async Task<IActionResult> Update(int id, CreateProductDto dto)
    {
        var p = await db.Products.Include(p => p.Images).Include(p => p.Variants).ThenInclude(v => v.Attributes).Include(p => p.Attributes).FirstOrDefaultAsync(p => p.Id == id);
        if (p is null) return NotFound();
        if (!IsAdmin && p.SellerId != UserId) return Forbid();
        p.Name = dto.Name; p.Description = dto.Description; p.CategoryId = dto.CategoryId; p.BrandId = dto.BrandId;
        p.Price = dto.Price; p.SalePrice = dto.SalePrice;
        await db.SaveChangesAsync();
        return NoContent();
    }

    [HttpGet("orders")]
    public async Task<ActionResult<List<OrderDto>>> Orders()
    {
        // seller sees orders containing their products
        var myProductIds = await db.Products.Where(p => IsAdmin || p.SellerId == UserId).Select(p => p.Id).ToListAsync();
        var orders = await db.Orders.Where(o => o.Items.Any(i => i.ProductId.HasValue && myProductIds.Contains(i.ProductId.Value)))
            .Include(o => o.Items).Include(o => o.StatusHistory).OrderByDescending(o => o.CreatedAt).ToListAsync();
        return orders.Select(o => new OrderDto(o.Id, o.UserId, "", o.CreatedAt, o.Status.ToString(), o.FirstName, o.LastName, o.Phone, o.Email, o.DeliveryMethod, o.City, o.Address, o.PaymentMethod, o.DeliveryCost, o.Discount, o.Total, o.CouponCode, o.Items.Select(i => new OrderItemDto(i.Id, i.ProductId, i.ProductName, i.VariantInfo, i.UnitPrice, i.Quantity)).ToList(), o.StatusHistory.Select(h => new OrderStatusHistoryDto(h.Id, h.Status.ToString(), h.ChangedAt, h.Note)).ToList())).ToList();
    }

    [HttpGet("stats")]
    public async Task<ActionResult<object>> Stats()
    {
        var myProductIds = await db.Products.Where(p => IsAdmin || p.SellerId == UserId).Select(p => p.Id).ToListAsync();
        var products = myProductIds.Count;
        var revenue = await db.OrderItems.Where(i => i.ProductId.HasValue && myProductIds.Contains(i.ProductId.Value)).SumAsync(i => (decimal?)(i.UnitPrice * i.Quantity)) ?? 0;
        return new { products, revenue };
    }
}
