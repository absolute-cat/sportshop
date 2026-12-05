using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SportShop.Api.Data;
using SportShop.Api.Dtos;
using SportShop.Api.Models;
using SportShop.Api.Services;

namespace SportShop.Api.Controllers;

[ApiController, Authorize, Route("api/orders")]
public class OrdersController(AppDbContext db) : ControllerBase
{
    // Вартість доставки (має збігатися зі значеннями у frontend/src/types.ts)
    private static readonly Dictionary<string, decimal> DeliveryCosts = new()
    {
        ["nova"] = 80, ["courier"] = 150, ["pickup"] = 0
    };

    private int UserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpPost]
    public async Task<ActionResult<OrderDto>> Create(OrderCreateDto dto)
    {
        if (!DeliveryCosts.TryGetValue(dto.DeliveryMethod, out var deliveryCost))
            return BadRequest(new { message = "Невідомий спосіб доставки" });
        if (dto.PaymentMethod is not ("card" or "cod"))
            return BadRequest(new { message = "Невідомий спосіб оплати" });
        if (dto.DeliveryMethod != "pickup" && (string.IsNullOrWhiteSpace(dto.City) || string.IsNullOrWhiteSpace(dto.Address)))
            return BadRequest(new { message = "Вкажіть місто та відділення або адресу доставки" });

        // Атомарне оформлення: перевірка залишків, списання зі складу і створення замовлення — в одній транзакції
        await using var tx = await db.Database.BeginTransactionAsync();

        var ids = dto.Items.Select(i => i.ProductId).Distinct().ToList();
        var products = await db.Products.Where(p => ids.Contains(p.Id)).ToDictionaryAsync(p => p.Id);

        var order = new Order
        {
            UserId = UserId,
            FirstName = dto.FirstName.Trim(), LastName = dto.LastName.Trim(),
            Phone = dto.Phone.Trim(), Email = dto.Email.Trim(),
            DeliveryMethod = dto.DeliveryMethod, City = dto.City.Trim(), Address = dto.Address.Trim(),
            PaymentMethod = dto.PaymentMethod, DeliveryCost = deliveryCost
        };

        foreach (var item in dto.Items)
        {
            if (!products.TryGetValue(item.ProductId, out var p))
                return BadRequest(new { message = $"Товар №{item.ProductId} не знайдено" });
            if (p.Stock < item.Quantity)
                return BadRequest(new { message = $"Недостатньо товару «{p.Name}» на складі (доступно: {p.Stock} шт.)" });

            p.Stock -= item.Quantity;
            order.Items.Add(new OrderItem
            {
                ProductId = p.Id, ProductName = p.Name, UnitPrice = p.Price,
                Quantity = item.Quantity, Size = item.Size, Color = item.Color
            });
        }

        order.Total = order.Items.Sum(i => i.UnitPrice * i.Quantity) + deliveryCost; // ціна береться з БД, не з клієнта
        db.Orders.Add(order);

        try
        {
            await db.SaveChangesAsync();
            await tx.CommitAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            return Conflict(new { message = "Наявність товару змінилася. Оновіть кошик і спробуйте ще раз." });
        }
        return CreatedAtAction(nameof(Get), new { id = order.Id }, order.ToDto());
    }

    [HttpGet("my")]
    public async Task<List<OrderDto>> My()
    {
        var uid = UserId;
        var orders = await db.Orders.AsNoTracking().Include(o => o.Items)
            .Where(o => o.UserId == uid).OrderByDescending(o => o.CreatedAt).ToListAsync();
        return orders.Select(o => o.ToDto()).ToList();
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<OrderDto>> Get(int id)
    {
        var order = await db.Orders.AsNoTracking().Include(o => o.Items).FirstOrDefaultAsync(o => o.Id == id);
        if (order is null || (order.UserId != UserId && !User.IsInRole("Admin")))
            return NotFound(new { message = "Замовлення не знайдено" });
        return order.ToDto();
    }
}
