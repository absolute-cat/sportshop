using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using SportShop.Api.Data;
using SportShop.Api.Dtos;
using SportShop.Api.Models;

namespace SportShop.Api.Controllers;

[Authorize(Roles = "Admin")]
[ApiController]
[Route("api/admin")]
public class AdminController(AppDbContext db) : ControllerBase
{
    [HttpGet("stats")]
    public async Task<ActionResult<AdminStatsDto>> Stats()
    {
        var totalOrders = await db.Orders.CountAsync();
        var revenue = await db.Orders.Where(o => o.Status != OrderStatus.Cancelled).SumAsync(o => (decimal?)o.Total) ?? 0;
        var customers = await db.Users.CountAsync(u => u.Role == UserRole.Customer);
        var products = await db.Products.CountAsync();
        var sellers = await db.Users.CountAsync(u => u.Role == UserRole.Seller);
        var pending = await db.Products.CountAsync(p => p.Status == ProductStatus.Pending);
        var lowStock = await db.ProductVariants.CountAsync(v => v.Stock < 5);
        return new AdminStatsDto(totalOrders, revenue, customers, products, sellers, pending, lowStock);
    }

    [HttpGet("users")]
    public async Task<ActionResult<List<object>>> Users([FromQuery] string? role)
    {
        var q = db.Users.AsQueryable();
        if (!string.IsNullOrWhiteSpace(role) && Enum.TryParse<UserRole>(role, true, out var r)) q = q.Where(u => u.Role == r);
        var list = await q.OrderBy(u => u.Id).ToListAsync();
        return list.Select(u => new { u.Id, u.Email, u.FirstName, u.LastName, u.Phone, Role = u.Role.ToString(), u.IsActive, u.CreatedAt }).ToList<object>();
    }

    [HttpPost("users/seller")]
    public async Task<IActionResult> CreateSeller([FromBody] RegisterDto dto)
    {
        if (await db.Users.AnyAsync(u => u.Email == dto.Email)) return BadRequest(new { message = "Email зайнятий" });
        var u = new User { Email = dto.Email, PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password), FirstName = dto.FirstName, LastName = dto.LastName, Phone = dto.Phone ?? "", Role = UserRole.Seller };
        db.Users.Add(u);
        await db.SaveChangesAsync();
        return Ok(new { u.Id });
    }

    [HttpPut("users/{id}/toggle")]
    public async Task<IActionResult> ToggleUser(int id)
    {
        var u = await db.Users.FindAsync(id);
        if (u is null) return NotFound();
        u.IsActive = !u.IsActive;
        await db.SaveChangesAsync();
        return NoContent();
    }

    [HttpGet("orders")]
    public async Task<ActionResult<List<OrderDto>>> Orders([FromQuery] string? status)
    {
        var q = db.Orders.Include(o => o.Items).Include(o => o.StatusHistory).AsQueryable();
        if (!string.IsNullOrWhiteSpace(status) && Enum.TryParse<OrderStatus>(status, true, out var s)) q = q.Where(o => o.Status == s);
        var list = await q.OrderByDescending(o => o.CreatedAt).ToListAsync();
        return list.Select(o => new OrderDto(o.Id, o.UserId, "", o.CreatedAt, o.Status.ToString(), o.FirstName, o.LastName, o.Phone, o.Email, o.DeliveryMethod, o.City, o.Address, o.PaymentMethod, o.DeliveryCost, o.Discount, o.Total, o.CouponCode, o.Items.Select(i => new OrderItemDto(i.Id, i.ProductId, i.ProductName, i.VariantInfo, i.UnitPrice, i.Quantity)).ToList(), o.StatusHistory.Select(h => new OrderStatusHistoryDto(h.Id, h.Status.ToString(), h.ChangedAt, h.Note)).ToList())).ToList();
    }

    [HttpPut("orders/{id}/status")]
    public async Task<IActionResult> UpdateOrderStatus(int id, UpdateOrderStatusDto dto)
    {
        var o = await db.Orders.Include(o => o.Items).ThenInclude(i => i.Variant).FirstOrDefaultAsync(o => o.Id == id);
        if (o is null) return NotFound();
        if (!Enum.TryParse<OrderStatus>(dto.Status, true, out var newStatus)) return BadRequest();
        // restore stock on cancel
        if (newStatus == OrderStatus.Cancelled && o.Status != OrderStatus.Cancelled)
        {
            foreach (var i in o.Items)
            {
                if (i.VariantId.HasValue)
                {
                    var v = await db.ProductVariants.FindAsync(i.VariantId.Value);
                    if (v != null) v.Stock += i.Quantity;
                }
            }
        }
        o.Status = newStatus;
        o.StatusHistory.Add(new OrderStatusHistory { Status = newStatus, Note = dto.Note });
        await db.SaveChangesAsync();
        return NoContent();
    }

    [HttpGet("products")]
    public async Task<ActionResult<List<ProductListDto>>> Products([FromQuery] string? status)
    {
        var q = db.Products.Include(p => p.Brand).Include(p => p.Category).Include(p => p.Images).Include(p => p.Variants).AsQueryable();
        if (!string.IsNullOrWhiteSpace(status) && Enum.TryParse<ProductStatus>(status, true, out var s)) q = q.Where(p => p.Status == s);
        var list = await q.OrderByDescending(p => p.CreatedAt).ToListAsync();
        return list.Select(p => new ProductListDto(p.Id, p.Name, p.Brand?.Name, p.CategoryId, p.Category?.Name ?? "", p.Price, p.SalePrice, p.Rating, p.ReviewsCount, p.IsPopular, p.IsNew, p.IsHit, p.Images.OrderBy(i => i.SortOrder).FirstOrDefault()?.Url, p.Variants.Sum(v => v.Stock))).ToList();
    }

    [HttpGet("moderation")]
    public async Task<ActionResult<List<ProductListDto>>> Moderation() =>
        await Products(ProductStatus.Pending.ToString());

    [HttpPut("products/{id}/moderate")]
    public async Task<IActionResult> Moderate(int id, ModerateProductDto dto)
    {
        var p = await db.Products.FindAsync(id);
        if (p is null) return NotFound();
        var from = p.Status;
        if (dto.Action == "approve") p.Status = ProductStatus.Published;
        else if (dto.Action == "reject") { p.Status = ProductStatus.Rejected; p.RejectionReason = dto.Reason; }
        else if (dto.Action == "hide") p.Status = ProductStatus.Hidden;
        else return BadRequest();
        db.ProductModerationHistories.Add(new ProductModerationHistory { ProductId = id, FromStatus = from, ToStatus = p.Status, Note = dto.Reason, ChangedByUserId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!) });
        await db.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("products/{id}")]
    public async Task<IActionResult> DeleteProduct(int id)
    {
        var p = await db.Products.FindAsync(id);
        if (p is null) return NotFound();
        db.Products.Remove(p);
        await db.SaveChangesAsync();
        return NoContent();
    }

    // Coupons
    [HttpGet("coupons")]
    public async Task<ActionResult<List<CouponDto>>> Coupons() =>
        await db.Coupons.Select(c => new CouponDto(c.Id, c.Code, c.Type.ToString(), c.Value, c.MinOrderAmount, c.StartDate, c.EndDate, c.MaxUses, c.UsedCount, c.MaxUsesPerUser, c.IsActive)).ToListAsync();

    [HttpPost("coupons")]
    public async Task<IActionResult> CreateCoupon(CreateCouponDto dto)
    {
        var c = new Coupon { Code = dto.Code, Type = Enum.Parse<DiscountType>(dto.Type, true), Value = dto.Value, MinOrderAmount = dto.MinOrderAmount, StartDate = dto.StartDate, EndDate = dto.EndDate, MaxUses = dto.MaxUses, MaxUsesPerUser = dto.MaxUsesPerUser, IsActive = dto.IsActive };
        db.Coupons.Add(c);
        await db.SaveChangesAsync();
        return Ok(new { c.Id });
    }

    [HttpDelete("coupons/{id}")]
    public async Task<IActionResult> DeleteCoupon(int id)
    {
        var c = await db.Coupons.FindAsync(id);
        if (c is null) return NotFound();
        db.Coupons.Remove(c);
        await db.SaveChangesAsync();
        return NoContent();
    }

    // Banners
    [HttpGet("banners")]
    public async Task<ActionResult<List<BannerDto>>> Banners() =>
        await db.Banners.OrderBy(b => b.SortOrder).Select(b => new BannerDto(b.Id, b.Title, b.Subtitle, b.ImageUrl, b.LinkUrl, b.SortOrder, b.IsActive)).ToListAsync();

    [HttpPost("banners")]
    public async Task<IActionResult> CreateBanner(CreateBannerDto dto)
    {
        var b = new Banner { Title = dto.Title, Subtitle = dto.Subtitle, ImageUrl = dto.ImageUrl, LinkUrl = dto.LinkUrl, SortOrder = dto.SortOrder, IsActive = dto.IsActive };
        db.Banners.Add(b);
        await db.SaveChangesAsync();
        return Ok(new { b.Id });
    }

    [HttpDelete("banners/{id}")]
    public async Task<IActionResult> DeleteBanner(int id)
    {
        var b = await db.Banners.FindAsync(id);
        if (b is null) return NotFound();
        db.Banners.Remove(b);
        await db.SaveChangesAsync();
        return NoContent();
    }

    // Blog
    [HttpGet("blog")]
    public async Task<ActionResult<List<BlogPostDto>>> BlogPosts() =>
        await db.BlogPosts.Include(b => b.Category).OrderByDescending(b => b.PublishedAt).Select(b => new BlogPostDto(b.Id, b.Title, b.Summary, b.Content, b.ImageUrl, b.CategoryId, b.Category != null ? b.Category.Name : null, b.PublishedAt, b.IsPublished)).ToListAsync();

    [HttpPost("blog")]
    public async Task<IActionResult> CreateBlogPost(CreateBlogPostDto dto)
    {
        var b = new BlogPost { Title = dto.Title, Summary = dto.Summary, Content = dto.Content, ImageUrl = dto.ImageUrl, CategoryId = dto.CategoryId, IsPublished = dto.IsPublished };
        db.BlogPosts.Add(b);
        await db.SaveChangesAsync();
        return Ok(new { b.Id });
    }

    [HttpDelete("blog/{id}")]
    public async Task<IActionResult> DeleteBlogPost(int id)
    {
        var b = await db.BlogPosts.FindAsync(id);
        if (b is null) return NotFound();
        db.BlogPosts.Remove(b);
        await db.SaveChangesAsync();
        return NoContent();
    }
}

// Public banners & blog endpoints
[ApiController]
[Route("api/banners")]
public class BannersPublicController(AppDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<BannerDto>>> Get() =>
        await db.Banners.Where(b => b.IsActive).OrderBy(b => b.SortOrder).Select(b => new BannerDto(b.Id, b.Title, b.Subtitle, b.ImageUrl, b.LinkUrl, b.SortOrder, b.IsActive)).ToListAsync();
}

[ApiController]
[Route("api/blog")]
public class BlogPublicController(AppDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<BlogPostDto>>> Get([FromQuery] int? category) =>
        await db.BlogPosts.Where(b => b.IsPublished).Where(b => category == null || b.CategoryId == category)
            .Include(b => b.Category).OrderByDescending(b => b.PublishedAt)
            .Select(b => new BlogPostDto(b.Id, b.Title, b.Summary, b.Content, b.ImageUrl, b.CategoryId, b.Category != null ? b.Category.Name : null, b.PublishedAt, b.IsPublished)).ToListAsync();

    [HttpGet("{id}")]
    public async Task<ActionResult<BlogPostDto>> GetById(int id)
    {
        var b = await db.BlogPosts.Include(x => x.Category).FirstOrDefaultAsync(x => x.Id == id);
        if (b is null) return NotFound();
        return new BlogPostDto(b.Id, b.Title, b.Summary, b.Content, b.ImageUrl, b.CategoryId, b.Category?.Name, b.PublishedAt, b.IsPublished);
    }

    [HttpGet("categories")]
    public async Task<ActionResult<List<BlogCategoryDto>>> Categories() =>
        await db.BlogCategories.Select(c => new BlogCategoryDto(c.Id, c.Name)).ToListAsync();
}

[ApiController]
[Route("api/coupons")]
public class CouponsPublicController(AppDbContext db) : ControllerBase
{
    [HttpPost("validate")]
    [Authorize]
    public async Task<ActionResult<object>> Validate([FromQuery] string code, [FromQuery] decimal subtotal)
    {
        var coupon = await db.Coupons.FirstOrDefaultAsync(c => c.Code == code && c.IsActive);
        if (coupon is null) return BadRequest(new { message = "Промокод не знайдено" });
        if (DateTime.UtcNow < coupon.StartDate || DateTime.UtcNow > coupon.EndDate) return BadRequest(new { message = "Промокод не активний" });
        if (coupon.MaxUses.HasValue && coupon.UsedCount >= coupon.MaxUses) return BadRequest(new { message = "Ліміт використань вичерпано" });
        if (subtotal < coupon.MinOrderAmount) return BadRequest(new { message = $"Мінімальна сума замовлення {coupon.MinOrderAmount} ₴" });
        var discount = coupon.Type == DiscountType.Percent ? subtotal * coupon.Value / 100 : coupon.Value;
        return Ok(new { code = coupon.Code, discount, type = coupon.Type.ToString(), value = coupon.Value });
    }
}
