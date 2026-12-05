using System.ComponentModel.DataAnnotations;

namespace SportShop.Api.Dtos;

// ---------- Вхідні DTO (з валідацією) ----------
public class RegisterDto
{
    [Required(ErrorMessage = "Вкажіть email"), EmailAddress(ErrorMessage = "Некоректний email"), MaxLength(200)]
    public string Email { get; set; } = "";
    [Required(ErrorMessage = "Вкажіть пароль"), MinLength(6, ErrorMessage = "Пароль має містити щонайменше 6 символів"), MaxLength(100)]
    public string Password { get; set; } = "";
    [Required(ErrorMessage = "Вкажіть ім'я"), MaxLength(100)]
    public string FirstName { get; set; } = "";
    [Required(ErrorMessage = "Вкажіть прізвище"), MaxLength(100)]
    public string LastName { get; set; } = "";
    [MaxLength(30)] public string Phone { get; set; } = "";
}

public class LoginDto
{
    [Required(ErrorMessage = "Вкажіть email")] public string Email { get; set; } = "";
    [Required(ErrorMessage = "Вкажіть пароль")] public string Password { get; set; } = "";
}

public class UpdateProfileDto
{
    [Required(ErrorMessage = "Вкажіть ім'я"), MaxLength(100)] public string FirstName { get; set; } = "";
    [Required(ErrorMessage = "Вкажіть прізвище"), MaxLength(100)] public string LastName { get; set; } = "";
    [MaxLength(30)] public string Phone { get; set; } = "";
}

public class ChangePasswordDto
{
    [Required(ErrorMessage = "Вкажіть поточний пароль")] public string CurrentPassword { get; set; } = "";
    [Required, MinLength(6, ErrorMessage = "Новий пароль має містити щонайменше 6 символів"), MaxLength(100)]
    public string NewPassword { get; set; } = "";
}

public class ProductQuery
{
    public string? Search { get; set; }
    public int[]? Category { get; set; }
    public string[]? Brand { get; set; }
    public string? Size { get; set; }
    public decimal? MinPrice { get; set; }
    public decimal? MaxPrice { get; set; }
    public string? Sort { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 12;
}

public class ProductSaveDto
{
    [Required(ErrorMessage = "Вкажіть назву"), MaxLength(200)] public string Name { get; set; } = "";
    [MaxLength(100)] public string Brand { get; set; } = "";
    public string Description { get; set; } = "";
    [Range(0.01, 10000000, ErrorMessage = "Ціна має бути більшою за 0")] public decimal Price { get; set; }
    [Range(0, 100000, ErrorMessage = "Кількість має бути від 0")] public int Stock { get; set; }
    [MaxLength(500)] public string Image { get; set; } = "📦";
    public string Sizes { get; set; } = "";
    public string Colors { get; set; } = "";
    public string Characteristics { get; set; } = "";
    public bool IsPopular { get; set; }
    [Range(1, int.MaxValue, ErrorMessage = "Оберіть категорію")] public int CategoryId { get; set; }
}

public class CategorySaveDto
{
    [Required(ErrorMessage = "Вкажіть назву категорії"), MaxLength(100)] public string Name { get; set; } = "";
}

public class OrderItemCreateDto
{
    public int ProductId { get; set; }
    [Range(1, 100, ErrorMessage = "Кількість має бути від 1 до 100")] public int Quantity { get; set; }
    public string? Size { get; set; }
    public string? Color { get; set; }
}

public class OrderCreateDto
{
    [Required(ErrorMessage = "Вкажіть ім'я"), MaxLength(100)] public string FirstName { get; set; } = "";
    [Required(ErrorMessage = "Вкажіть прізвище"), MaxLength(100)] public string LastName { get; set; } = "";
    [Required(ErrorMessage = "Вкажіть телефон"), MaxLength(30)] public string Phone { get; set; } = "";
    [Required(ErrorMessage = "Вкажіть email"), EmailAddress(ErrorMessage = "Некоректний email")] public string Email { get; set; } = "";
    [Required] public string DeliveryMethod { get; set; } = "";
    [MaxLength(100)] public string City { get; set; } = "";
    [MaxLength(300)] public string Address { get; set; } = "";
    [Required] public string PaymentMethod { get; set; } = "";
    [Required, MinLength(1, ErrorMessage = "Кошик порожній")] public List<OrderItemCreateDto> Items { get; set; } = new();
}

public class StatusDto { [Required] public string Status { get; set; } = ""; }

// ---------- Вихідні DTO ----------
public record UserDto(int Id, string Email, string FirstName, string LastName, string Phone, string Role);
public record AuthResponse(string Token, UserDto User);
public record CategoryDto(int Id, string Name, int ProductCount);
public record ProductDto(int Id, string Name, string Description, string Brand, decimal Price, int Stock, string Image,
    string[] Sizes, string[] Colors, string Characteristics, double Rating, int ReviewsCount, bool IsPopular,
    int CategoryId, string CategoryName);
public record PagedResult<T>(List<T> Items, int Total, int Page, int PageSize);
public record OrderItemDto(int? ProductId, string ProductName, decimal UnitPrice, int Quantity, string? Size, string? Color);
public record OrderDto(int Id, DateTime CreatedAt, string Status, string FirstName, string LastName, string Phone, string Email,
    string DeliveryMethod, string City, string Address, string PaymentMethod, decimal DeliveryCost, decimal Total,
    List<OrderItemDto> Items);
public record AdminUserDto(int Id, string Email, string FirstName, string LastName, string Phone, string Role,
    DateTime CreatedAt, int OrdersCount);
public record DayStat(string Date, int Orders, decimal Revenue);
public record StatsDto(int OrdersCount, decimal Revenue, int UsersCount, int ProductsCount, int ItemsSold,
    List<DayStat> Last7Days, List<OrderDto> RecentOrders);
