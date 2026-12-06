using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SportShop.Api.Models;

public enum UserRole { Customer, Seller, Admin }
public enum ProductStatus { Draft, Pending, Published, Rejected, Hidden }
public enum OrderStatus { New, Confirmed, Processing, Shipped, Delivered, Completed, Cancelled }
public enum DiscountType { Percent, Fixed }

public class User
{
    public int Id { get; set; }
    [MaxLength(200)] public string Email { get; set; } = "";
    public string PasswordHash { get; set; } = "";
    [MaxLength(100)] public string FirstName { get; set; } = "";
    [MaxLength(100)] public string LastName { get; set; } = "";
    [MaxLength(30)] public string Phone { get; set; } = "";
    public UserRole Role { get; set; } = UserRole.Customer;
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public List<Order> Orders { get; set; } = new();
    public List<Review> Reviews { get; set; } = new();
    public List<WishlistItem> Wishlist { get; set; } = new();
    public List<CartItem> CartItems { get; set; } = new();
}

public class Category
{
    public int Id { get; set; }
    [MaxLength(100)] public string Name { get; set; } = "";
    [MaxLength(100)] public string Slug { get; set; } = "";
    public int? ParentId { get; set; }
    public Category? Parent { get; set; }
    public List<Category> Children { get; set; } = new();
    public List<Product> Products { get; set; } = new();
    public List<CategoryAttributeTemplate> Templates { get; set; } = new();
}

public class Brand
{
    public int Id { get; set; }
    [MaxLength(100)] public string Name { get; set; } = "";
    public List<Product> Products { get; set; } = new();
}

public class AttributeDefinition
{
    public int Id { get; set; }
    [MaxLength(100)] public string Name { get; set; } = "";
    [MaxLength(50)] public string DataType { get; set; } = "string"; // string, number, bool
    public bool IsFilterable { get; set; } = true;
    public List<AttributeValue> Values { get; set; } = new();
}

public class AttributeValue
{
    public int Id { get; set; }
    public int AttributeDefinitionId { get; set; }
    public AttributeDefinition? AttributeDefinition { get; set; }
    [MaxLength(200)] public string Value { get; set; } = "";
}

public class CategoryAttributeTemplate
{
    public int Id { get; set; }
    public int CategoryId { get; set; }
    public Category? Category { get; set; }
    public int AttributeDefinitionId { get; set; }
    public AttributeDefinition? AttributeDefinition { get; set; }
    public bool IsRequired { get; set; }
    public int SortOrder { get; set; }
}

public class Product
{
    public int Id { get; set; }
    [MaxLength(200)] public string Name { get; set; } = "";
    public string Description { get; set; } = "";
    public int? BrandId { get; set; }
    public Brand? Brand { get; set; }
    public int CategoryId { get; set; }
    public Category? Category { get; set; }
    public int? SellerId { get; set; }
    public User? Seller { get; set; }
    public ProductStatus Status { get; set; } = ProductStatus.Draft;
    [MaxLength(500)] public string? RejectionReason { get; set; }
    public decimal Price { get; set; }
    public decimal? SalePrice { get; set; }
    public double Rating { get; set; }
    public int ReviewsCount { get; set; }
    public bool IsPopular { get; set; }
    public bool IsNew { get; set; }
    public bool IsHit { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public List<ProductImage> Images { get; set; } = new();
    public List<ProductVariant> Variants { get; set; } = new();
    public List<ProductAttribute> Attributes { get; set; } = new();
    public List<Review> Reviews { get; set; } = new();
}

public class ProductImage
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public Product? Product { get; set; }
    [MaxLength(500)] public string Url { get; set; } = "";
    public int SortOrder { get; set; }
}

public class ProductVariant
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public Product? Product { get; set; }
    [MaxLength(100)] public string Sku { get; set; } = "";
    public decimal Price { get; set; }
    public decimal? SalePrice { get; set; }
    public int Stock { get; set; }
    public bool IsActive { get; set; } = true;
    public List<VariantAttribute> Attributes { get; set; } = new();
}

public class VariantAttribute
{
    public int Id { get; set; }
    public int ProductVariantId { get; set; }
    public ProductVariant? ProductVariant { get; set; }
    public int AttributeDefinitionId { get; set; }
    public AttributeDefinition? AttributeDefinition { get; set; }
    public int AttributeValueId { get; set; }
    public AttributeValue? AttributeValue { get; set; }
}

public class ProductAttribute
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public Product? Product { get; set; }
    public int AttributeDefinitionId { get; set; }
    public AttributeDefinition? AttributeDefinition { get; set; }
    public int AttributeValueId { get; set; }
    public AttributeValue? AttributeValue { get; set; }
}

public class CartItem
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public User? User { get; set; }
    public int ProductId { get; set; }
    public Product? Product { get; set; }
    public int? VariantId { get; set; }
    public ProductVariant? Variant { get; set; }
    public int Quantity { get; set; }
}

public class WishlistItem
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public User? User { get; set; }
    public int ProductId { get; set; }
    public Product? Product { get; set; }
}

public class Review
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public Product? Product { get; set; }
    public int UserId { get; set; }
    public User? User { get; set; }
    public int Rating { get; set; }
    public string Text { get; set; } = "";
    public bool IsVerifiedPurchase { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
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
    public string? CouponCode { get; set; }
    public decimal Discount { get; set; }
    public List<OrderItem> Items { get; set; } = new();
    public List<OrderStatusHistory> StatusHistory { get; set; } = new();
}

public class OrderItem
{
    public int Id { get; set; }
    public int OrderId { get; set; }
    public Order? Order { get; set; }
    public int? ProductId { get; set; }
    public Product? Product { get; set; }
    public int? VariantId { get; set; }
    public ProductVariant? Variant { get; set; }
    [MaxLength(200)] public string ProductName { get; set; } = "";
    [MaxLength(200)] public string? VariantInfo { get; set; }
    public decimal UnitPrice { get; set; }
    public int Quantity { get; set; }
}

public class OrderStatusHistory
{
    public int Id { get; set; }
    public int OrderId { get; set; }
    public Order? Order { get; set; }
    public OrderStatus Status { get; set; }
    public DateTime ChangedAt { get; set; } = DateTime.UtcNow;
    [MaxLength(500)] public string? Note { get; set; }
}

public class Coupon
{
    public int Id { get; set; }
    [MaxLength(50)] public string Code { get; set; } = "";
    public DiscountType Type { get; set; } = DiscountType.Percent;
    public decimal Value { get; set; }
    public decimal MinOrderAmount { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public int? MaxUses { get; set; }
    public int UsedCount { get; set; }
    public int? MaxUsesPerUser { get; set; }
    public bool IsActive { get; set; } = true;
    public List<CouponUsage> Usages { get; set; } = new();
}

public class CouponUsage
{
    public int Id { get; set; }
    public int CouponId { get; set; }
    public Coupon? Coupon { get; set; }
    public int UserId { get; set; }
    public User? User { get; set; }
    public DateTime UsedAt { get; set; } = DateTime.UtcNow;
}

public class Banner
{
    public int Id { get; set; }
    [MaxLength(200)] public string Title { get; set; } = "";
    [MaxLength(500)] public string Subtitle { get; set; } = "";
    [MaxLength(500)] public string ImageUrl { get; set; } = "";
    [MaxLength(500)] public string LinkUrl { get; set; } = "";
    public int SortOrder { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
}

public class BlogCategory
{
    public int Id { get; set; }
    [MaxLength(100)] public string Name { get; set; } = "";
    public List<BlogPost> Posts { get; set; } = new();
}

public class BlogPost
{
    public int Id { get; set; }
    [MaxLength(200)] public string Title { get; set; } = "";
    [MaxLength(500)] public string Summary { get; set; } = "";
    public string Content { get; set; } = "";
    [MaxLength(500)] public string ImageUrl { get; set; } = "";
    public int? CategoryId { get; set; }
    public BlogCategory? Category { get; set; }
    public DateTime PublishedAt { get; set; } = DateTime.UtcNow;
    public bool IsPublished { get; set; } = true;
}

public class ProductModerationHistory
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public Product? Product { get; set; }
    public ProductStatus FromStatus { get; set; }
    public ProductStatus ToStatus { get; set; }
    public int? ChangedByUserId { get; set; }
    public User? ChangedBy { get; set; }
    public string? Note { get; set; }
    public DateTime ChangedAt { get; set; } = DateTime.UtcNow;
}

public class InventoryTransaction
{
    public int Id { get; set; }
    public int? ProductId { get; set; }
    public Product? Product { get; set; }
    public int? VariantId { get; set; }
    public ProductVariant? Variant { get; set; }
    public int QuantityChange { get; set; }
    [MaxLength(100)] public string Reason { get; set; } = "";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
