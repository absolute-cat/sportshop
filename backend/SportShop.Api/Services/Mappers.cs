using SportShop.Api.Dtos;
using SportShop.Api.Models;

namespace SportShop.Api.Services;

public static class Mappers
{
    public static string[] SplitList(string s) =>
        s.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

    public static UserDto ToDto(this User u) => new(u.Id, u.Email, u.FirstName, u.LastName, u.Phone, u.Role);

    public static ProductDto ToDto(this Product p) => new(p.Id, p.Name, p.Description, p.Brand, p.Price, p.Stock, p.Image,
        SplitList(p.Sizes), SplitList(p.Colors), p.Characteristics, p.Rating, p.ReviewsCount, p.IsPopular,
        p.CategoryId, p.Category?.Name ?? "");

    public static OrderDto ToDto(this Order o) => new(o.Id, DateTime.SpecifyKind(o.CreatedAt, DateTimeKind.Utc), o.Status.ToString(),
        o.FirstName, o.LastName, o.Phone, o.Email, o.DeliveryMethod, o.City, o.Address, o.PaymentMethod,
        o.DeliveryCost, o.Total,
        o.Items.Select(i => new OrderItemDto(i.ProductId, i.ProductName, i.UnitPrice, i.Quantity, i.Size, i.Color)).ToList());
}
