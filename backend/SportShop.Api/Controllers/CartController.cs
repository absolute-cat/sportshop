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
[Route("api/cart")]
public class CartController(AppDbContext db) : ControllerBase
{
    private int UserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpGet]
    public async Task<ActionResult<List<CartItemDto>>> Get()
    {
        var items = await db.CartItems.Where(c => c.UserId == UserId)
            .Include(c => c.Product).ThenInclude(p => p.Images)
            .Include(c => c.Variant).ToListAsync();
        return items.Select(c => new CartItemDto(c.Id, c.ProductId, c.Product.Name,
            c.Product.Images.OrderBy(i => i.SortOrder).FirstOrDefault()?.Url,
            c.VariantId, c.Variant == null ? null : string.Join(", ", c.Variant.Attributes.Select(a => a.AttributeValue!.Value)),
            c.Variant?.Price ?? c.Product.Price, c.Quantity,
            c.Variant?.Stock ?? c.Product.Variants.Sum(v => v.Stock))).ToList();
    }

    [HttpPost]
    public async Task<IActionResult> Add(AddCartDto dto)
    {
        var existing = await db.CartItems.FirstOrDefaultAsync(c => c.UserId == UserId && c.ProductId == dto.ProductId && c.VariantId == dto.VariantId);
        if (existing != null) { existing.Quantity += dto.Quantity; }
        else db.CartItems.Add(new CartItem { UserId = UserId, ProductId = dto.ProductId, VariantId = dto.VariantId, Quantity = dto.Quantity });
        await db.SaveChangesAsync();
        return NoContent();
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] int quantity)
    {
        var c = await db.CartItems.FirstOrDefaultAsync(x => x.Id == id && x.UserId == UserId);
        if (c is null) return NotFound();
        if (quantity <= 0) db.CartItems.Remove(c);
        else c.Quantity = quantity;
        await db.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Remove(int id)
    {
        var c = await db.CartItems.FirstOrDefaultAsync(x => x.Id == id && x.UserId == UserId);
        if (c is null) return NotFound();
        db.CartItems.Remove(c);
        await db.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete]
    public async Task<IActionResult> Clear()
    {
        var items = await db.CartItems.Where(c => c.UserId == UserId).ToListAsync();
        db.CartItems.RemoveRange(items);
        await db.SaveChangesAsync();
        return NoContent();
    }
}

[Authorize]
[ApiController]
[Route("api/wishlist")]
public class WishlistController(AppDbContext db) : ControllerBase
{
    private int UserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpGet]
    public async Task<ActionResult<List<WishlistDto>>> Get()
    {
        var items = await db.WishlistItems.Where(w => w.UserId == UserId)
            .Include(w => w.Product).ThenInclude(p => p.Images).ToListAsync();
        return items.Select(w => new WishlistDto(w.Id, w.ProductId, w.Product.Name,
            w.Product.Images.OrderBy(i => i.SortOrder).FirstOrDefault()?.Url,
            w.Product.Price, w.Product.SalePrice)).ToList();
    }

    [HttpPost("{productId}")]
    public async Task<IActionResult> Add(int productId)
    {
        if (await db.WishlistItems.AnyAsync(w => w.UserId == UserId && w.ProductId == productId)) return NoContent();
        db.WishlistItems.Add(new WishlistItem { UserId = UserId, ProductId = productId });
        await db.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{productId}")]
    public async Task<IActionResult> Remove(int productId)
    {
        var w = await db.WishlistItems.FirstOrDefaultAsync(x => x.UserId == UserId && x.ProductId == productId);
        if (w is null) return NotFound();
        db.WishlistItems.Remove(w);
        await db.SaveChangesAsync();
        return NoContent();
    }
}

[ApiController]
[Route("api/products/{productId}/reviews")]
public class ReviewsController(AppDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<ReviewDto>>> Get(int productId)
    {
        var reviews = await db.Reviews.Where(r => r.ProductId == productId)
            .Include(r => r.User).OrderByDescending(r => r.CreatedAt).ToListAsync();
        return reviews.Select(r => new ReviewDto(r.Id, r.ProductId, r.UserId, $"{r.User.FirstName} {r.User.LastName}", r.Rating, r.Text, r.IsVerifiedPurchase, r.CreatedAt)).ToList();
    }

    [Authorize]
    [HttpPost]
    public async Task<IActionResult> Add(int productId, CreateReviewDto dto, [FromServices] IHttpContextAccessor ctx)
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var product = await db.Products.FindAsync(productId);
        if (product is null) return NotFound();
        var verified = await db.Orders.AnyAsync(o => o.UserId == userId && o.Items.Any(i => i.ProductId == productId) && o.Status == OrderStatus.Completed);
        db.Reviews.Add(new Review { ProductId = productId, UserId = userId, Rating = dto.Rating, Text = dto.Text, IsVerifiedPurchase = verified });
        await db.SaveChangesAsync();
        // recalc rating
        var all = await db.Reviews.Where(r => r.ProductId == productId).ToListAsync();
        product.Rating = all.Count == 0 ? 0 : all.Average(r => r.Rating);
        product.ReviewsCount = all.Count;
        await db.SaveChangesAsync();
        return NoContent();
    }
}

[Authorize]
[ApiController]
[Route("api/orders")]
public class OrdersController(AppDbContext db) : ControllerBase
{
    private int UserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpPost]
    public async Task<ActionResult<OrderDto>> Create(CreateOrderDto dto, [FromQuery] string? couponCode)
    {
        var cart = await db.CartItems.Where(c => c.UserId == UserId).Include(c => c.Product).Include(c => c.Variant).ToListAsync();
        if (cart.Count == 0) return BadRequest(new { message = "Кошик порожній" });

        using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            decimal subtotal = 0;
            var items = new List<OrderItem>();
            foreach (var c in cart)
            {
                var unitPrice = c.Variant?.Price ?? c.Product.Price;
                if (c.Variant != null)
                {
                    if (c.Variant.Stock < c.Quantity) return BadRequest(new { message = $"Недостатньо товару: {c.Product.Name}" });
                    c.Variant.Stock -= c.Quantity;
                }
                else
                {
                    // no variant, check product variants sum
                }
                subtotal += unitPrice * c.Quantity;
                items.Add(new OrderItem { ProductId = c.ProductId, VariantId = c.VariantId, ProductName = c.Product.Name, VariantInfo = c.Variant == null ? null : string.Join(", ", c.Variant.Attributes.Select(a => a.AttributeValue!.Value)), UnitPrice = unitPrice, Quantity = c.Quantity });
            }

            decimal discount = 0;
            string? appliedCoupon = null;
            if (!string.IsNullOrWhiteSpace(couponCode) || !string.IsNullOrWhiteSpace(dto.CouponCode))
            {
                var code = (couponCode ?? dto.CouponCode)!;
                var coupon = await db.Coupons.FirstOrDefaultAsync(c => c.Code == code && c.IsActive);
                if (coupon != null && DateTime.UtcNow >= coupon.StartDate && DateTime.UtcNow <= coupon.EndDate &&
                    (coupon.MaxUses == null || coupon.UsedCount < coupon.MaxUses) &&
                    subtotal >= coupon.MinOrderAmount)
                {
                    var userUses = await db.CouponUsages.CountAsync(u => u.CouponId == coupon.Id && u.UserId == UserId);
                    if (coupon.MaxUsesPerUser == null || userUses < coupon.MaxUsesPerUser)
                    {
                        discount = coupon.Type == DiscountType.Percent ? subtotal * coupon.Value / 100 : coupon.Value;
                        appliedCoupon = coupon.Code;
                        coupon.UsedCount++;
                        db.CouponUsages.Add(new CouponUsage { CouponId = coupon.Id, UserId = UserId });
                    }
                }
            }

            var deliveryCost = dto.DeliveryMethod == "courier" ? 100m : 0m;
            var total = subtotal - discount + deliveryCost;
            var order = new Order
            {
                UserId = UserId, FirstName = dto.FirstName, LastName = dto.LastName, Phone = dto.Phone, Email = dto.Email,
                DeliveryMethod = dto.DeliveryMethod, City = dto.City, Address = dto.Address, PaymentMethod = dto.PaymentMethod,
                DeliveryCost = deliveryCost, Discount = discount, CouponCode = appliedCoupon, Total = total, Items = items
            };
            order.StatusHistory.Add(new OrderStatusHistory { Status = OrderStatus.New });
            db.Orders.Add(order);
            db.CartItems.RemoveRange(cart);
            await db.SaveChangesAsync();
            await tx.CommitAsync();

            return CreatedAtAction(nameof(GetById), new { id = order.Id }, await ToDto(order.Id));
        }
        catch
        {
            await tx.RollbackAsync();
            throw;
        }
    }

    [HttpGet("my")]
    public async Task<ActionResult<List<OrderDto>>> My()
    {
        var orders = await db.Orders.Where(o => o.UserId == UserId).Include(o => o.Items).Include(o => o.StatusHistory).OrderByDescending(o => o.CreatedAt).ToListAsync();
        return orders.Select(ToDtoSync).ToList();
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<OrderDto>> GetById(int id)
    {
        var o = await db.Orders.Include(o => o.Items).Include(o => o.StatusHistory).FirstOrDefaultAsync(o => o.Id == id);
        if (o is null) return NotFound();
        var userIdClaim = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        if (o.UserId != userIdClaim && !User.IsInRole("Admin") && !User.IsInRole("Seller")) return Forbid();
        return ToDtoSync(o);
    }

    private async Task<OrderDto> ToDto(int id)
    {
        var o = await db.Orders.Include(o => o.Items).Include(o => o.StatusHistory).FirstAsync(o => o.Id == id);
        return ToDtoSync(o);
    }

    private static OrderDto ToDtoSync(Order o) => new(
        o.Id, o.UserId, "", o.CreatedAt, o.Status.ToString(), o.FirstName, o.LastName, o.Phone, o.Email, o.DeliveryMethod, o.City, o.Address, o.PaymentMethod, o.DeliveryCost, o.Discount, o.Total, o.CouponCode,
        o.Items.Select(i => new OrderItemDto(i.Id, i.ProductId, i.ProductName, i.VariantInfo, i.UnitPrice, i.Quantity)).ToList(),
        o.StatusHistory.Select(h => new OrderStatusHistoryDto(h.Id, h.Status.ToString(), h.ChangedAt, h.Note)).ToList());
}
