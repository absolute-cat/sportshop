using System.ComponentModel.DataAnnotations;

namespace SportShop.Api.Dtos;

public record RegisterDto([Required, EmailAddress] string Email, [Required, MinLength(6)] string Password, [Required] string FirstName, [Required] string LastName, string? Phone);
public record LoginDto([Required, EmailAddress] string Email, [Required] string Password);
public record AuthResponseDto(string Token, string Role, string FirstName, string LastName, int UserId);

public record CategoryDto(int Id, string Name, string Slug, int? ParentId, int ProductCount);
public record CreateCategoryDto([Required] string Name, int? ParentId);

public record BrandDto(int Id, string Name);
public record CreateBrandDto([Required] string Name);

public record AttributeDefinitionDto(int Id, string Name, string DataType, bool IsFilterable);
public record AttributeValueDto(int Id, int AttributeDefinitionId, string Value);

public record ProductImageDto(int Id, string Url, int SortOrder);
public record VariantAttributeDto(int AttributeDefinitionId, string AttributeName, int AttributeValueId, string Value);
public record ProductVariantDto(int Id, string Sku, decimal Price, decimal? SalePrice, int Stock, bool IsActive, List<VariantAttributeDto> Attributes);
public record ProductAttributeDto(int AttributeDefinitionId, string AttributeName, int AttributeValueId, string Value);

public record ProductDto(int Id, string Name, string Description, int? BrandId, string? BrandName, int CategoryId, string CategoryName, int? SellerId, string Status, string? RejectionReason, decimal Price, decimal? SalePrice, double Rating, int ReviewsCount, bool IsPopular, bool IsNew, bool IsHit, DateTime CreatedAt, List<ProductImageDto> Images, List<ProductVariantDto> Variants, List<ProductAttributeDto> Attributes);
public record ProductListDto(int Id, string Name, string? BrandName, int CategoryId, string CategoryName, decimal Price, decimal? SalePrice, double Rating, int ReviewsCount, bool IsPopular, bool IsNew, bool IsHit, string? ImageUrl, int TotalStock);

public record CreateProductDto([Required] string Name, string Description, int CategoryId, int? BrandId, decimal Price, decimal? SalePrice, List<string> Images, List<ProductAttributeDto> Attributes, List<CreateVariantDto> Variants);
public record CreateVariantDto(string Sku, decimal Price, decimal? SalePrice, int Stock, List<VariantAttributeDto> Attributes);

public record CreateReviewDto(int Rating, string Text);
public record ReviewDto(int Id, int ProductId, int UserId, string UserName, int Rating, string Text, bool IsVerifiedPurchase, DateTime CreatedAt);

public record CartItemDto(int Id, int ProductId, string ProductName, string? ImageUrl, int? VariantId, string? VariantInfo, decimal UnitPrice, int Quantity, int MaxStock);
public record AddCartDto(int ProductId, int? VariantId, int Quantity);

public record WishlistDto(int Id, int ProductId, string ProductName, string? ImageUrl, decimal Price, decimal? SalePrice);

public record OrderItemDto(int Id, int? ProductId, string ProductName, string? VariantInfo, decimal UnitPrice, int Quantity);
public record OrderDto(int Id, int UserId, string UserName, DateTime CreatedAt, string Status, string FirstName, string LastName, string Phone, string Email, string DeliveryMethod, string City, string Address, string PaymentMethod, decimal DeliveryCost, decimal Discount, decimal Total, string? CouponCode, List<OrderItemDto> Items, List<OrderStatusHistoryDto> History);
public record OrderStatusHistoryDto(int Id, string Status, DateTime ChangedAt, string? Note);
public record CreateOrderDto(string FirstName, string LastName, string Phone, string Email, string DeliveryMethod, string City, string Address, string PaymentMethod, string? CouponCode);

public record CouponDto(int Id, string Code, string Type, decimal Value, decimal MinOrderAmount, DateTime StartDate, DateTime EndDate, int? MaxUses, int UsedCount, int? MaxUsesPerUser, bool IsActive);
public record CreateCouponDto(string Code, string Type, decimal Value, decimal MinOrderAmount, DateTime StartDate, DateTime EndDate, int? MaxUses, int? MaxUsesPerUser, bool IsActive);

public record BannerDto(int Id, string Title, string Subtitle, string ImageUrl, string LinkUrl, int SortOrder, bool IsActive);
public record CreateBannerDto(string Title, string Subtitle, string ImageUrl, string LinkUrl, int SortOrder, bool IsActive);

public record BlogCategoryDto(int Id, string Name);
public record BlogPostDto(int Id, string Title, string Summary, string Content, string ImageUrl, int? CategoryId, string? CategoryName, DateTime PublishedAt, bool IsPublished);
public record CreateBlogPostDto(string Title, string Summary, string Content, string ImageUrl, int? CategoryId, bool IsPublished);

public record AdminStatsDto(int TotalOrders, decimal TotalRevenue, int TotalCustomers, int TotalProducts, int TotalSellers, int PendingModeration, int LowStock);
public record UpdateOrderStatusDto(string Status, string? Note);
public record ModerateProductDto(string Action, string? Reason);
