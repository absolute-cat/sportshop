using System.ComponentModel.DataAnnotations;

namespace SportShop.Api.Models;

public enum OrderStatus { New, Processing, Shipping, Completed, Cancelled }

public class User
{
    public int Id { get; set; }
    [MaxLength(200)] public string Email { get; set; } = "";
    public string PasswordHash { get; set; } = "";
    [MaxLength(100)] public string FirstName { get; set; } = "";
    [MaxLength(100)] public string LastName { get; set; } = "";
    [MaxLength(30)] public string Phone { get; set; } = "";
    [MaxLength(20)] public string Role { get; set; } = "User"; // "User" | "Admin"
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public List<Order> Orders { get; set; } = new();
}

public class Category
{
    public int Id { get; set; }
    [MaxLength(100)] public string Name { get; set; } = "";
    public List<Product> Products { get; set; } = new();
}

public class Product
{
    public int Id { get; set; }
    [MaxLength(200)] public string Name { get; set; } = "";
    public string Description { get; set; } = "";
    [MaxLength(100)] public string Brand { get; set; } = "";
    public decimal Price { get; set; }
    public int Stock { get; set; }
    [MaxLength(500)] public string Image { get; set; } = "📦";      // емодзі або URL
    [MaxLength(200)] public string Sizes { get; set; } = "";         // "S,M,L"
    [MaxLength(200)] public string Colors { get; set; } = "";        // "Чорний,Білий"
    public string Characteristics { get; set; } = "";               // рядки "Назва=Значення"
    public double Rating { get; set; }
    public int ReviewsCount { get; set; }
    public bool IsPopular { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public int CategoryId { get; set; }
    public Category? Category { get; set; }
    [Timestamp] public byte[] RowVersion { get; set; } = Array.Empty<byte>(); // оптимістичний контроль конкурентності
}

public class Order
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public User? User { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public OrderStatus Status { get; set; } = OrderStatus.New;
    [MaxLength(100)] public string FirstName { get; set; } = "";
    [MaxLength(100)] public string LastName { get; set; } = "";
    [MaxLength(30)] public string Phone { get; set; } = "";
    [MaxLength(200)] public string Email { get; set; } = "";
    [MaxLength(20)] public string DeliveryMethod { get; set; } = "";
    [MaxLength(100)] public string City { get; set; } = "";
    [MaxLength(300)] public string Address { get; set; } = "";
    [MaxLength(20)] public string PaymentMethod { get; set; } = "";
    public decimal DeliveryCost { get; set; }
    public decimal Total { get; set; }
    public List<OrderItem> Items { get; set; } = new();
}

public class OrderItem
{
    public int Id { get; set; }
    public int OrderId { get; set; }
    public Order? Order { get; set; }
    public int? ProductId { get; set; }
    public Product? Product { get; set; }
    [MaxLength(200)] public string ProductName { get; set; } = "";
    public decimal UnitPrice { get; set; }
    public int Quantity { get; set; }
    [MaxLength(20)] public string? Size { get; set; }
    [MaxLength(50)] public string? Color { get; set; }
}
