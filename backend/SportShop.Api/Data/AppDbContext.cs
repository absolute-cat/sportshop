using Microsoft.EntityFrameworkCore;
using SportShop.Api.Models;

namespace SportShop.Api.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Brand> Brands => Set<Brand>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<ProductImage> ProductImages => Set<ProductImage>();
    public DbSet<ProductVariant> ProductVariants => Set<ProductVariant>();
    public DbSet<AttributeDefinition> AttributeDefinitions => Set<AttributeDefinition>();
    public DbSet<AttributeValue> AttributeValues => Set<AttributeValue>();
    public DbSet<CategoryAttributeTemplate> CategoryAttributeTemplates => Set<CategoryAttributeTemplate>();
    public DbSet<VariantAttribute> VariantAttributes => Set<VariantAttribute>();
    public DbSet<ProductAttribute> ProductAttributes => Set<ProductAttribute>();
    public DbSet<CartItem> CartItems => Set<CartItem>();
    public DbSet<WishlistItem> WishlistItems => Set<WishlistItem>();
    public DbSet<Review> Reviews => Set<Review>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();
    public DbSet<OrderStatusHistory> OrderStatusHistories => Set<OrderStatusHistory>();
    public DbSet<Coupon> Coupons => Set<Coupon>();
    public DbSet<CouponUsage> CouponUsages => Set<CouponUsage>();
    public DbSet<Banner> Banners => Set<Banner>();
    public DbSet<BlogCategory> BlogCategories => Set<BlogCategory>();
    public DbSet<BlogPost> BlogPosts => Set<BlogPost>();
    public DbSet<ProductModerationHistory> ProductModerationHistories => Set<ProductModerationHistory>();
    public DbSet<InventoryTransaction> InventoryTransactions => Set<InventoryTransaction>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<User>().HasIndex(u => u.Email).IsUnique();

        b.Entity<Category>().HasOne(c => c.Parent).WithMany(c => c.Children)
            .HasForeignKey(c => c.ParentId).OnDelete(DeleteBehavior.Restrict);

        b.Entity<Product>().Property(p => p.Price).HasPrecision(18, 2);
        b.Entity<Product>().Property(p => p.SalePrice).HasPrecision(18, 2);
        b.Entity<Product>().HasOne(p => p.Category).WithMany(c => c.Products)
            .HasForeignKey(p => p.CategoryId).OnDelete(DeleteBehavior.Restrict);
        b.Entity<Product>().HasOne(p => p.Brand).WithMany(br => br.Products)
            .HasForeignKey(p => p.BrandId).OnDelete(DeleteBehavior.SetNull);
        b.Entity<Product>().HasOne(p => p.Seller).WithMany()
            .HasForeignKey(p => p.SellerId).OnDelete(DeleteBehavior.SetNull);

        b.Entity<ProductVariant>().Property(v => v.Price).HasPrecision(18, 2);
        b.Entity<ProductVariant>().Property(v => v.SalePrice).HasPrecision(18, 2);

        b.Entity<Order>().Property(o => o.Total).HasPrecision(18, 2);
        b.Entity<Order>().Property(o => o.DeliveryCost).HasPrecision(18, 2);
        b.Entity<Order>().Property(o => o.Discount).HasPrecision(18, 2);
        b.Entity<Order>().Property(o => o.Status).HasConversion<string>().HasMaxLength(20);

        b.Entity<OrderItem>().Property(i => i.UnitPrice).HasPrecision(18, 2);
        b.Entity<OrderItem>().HasOne(i => i.Product).WithMany()
            .HasForeignKey(i => i.ProductId).OnDelete(DeleteBehavior.SetNull);
        b.Entity<OrderItem>().HasOne(i => i.Variant).WithMany()
            .HasForeignKey(i => i.VariantId).OnDelete(DeleteBehavior.SetNull);

        b.Entity<OrderStatusHistory>().Property(h => h.Status).HasConversion<string>().HasMaxLength(20);

        b.Entity<Coupon>().Property(c => c.Value).HasPrecision(18, 2);
        b.Entity<Coupon>().Property(c => c.MinOrderAmount).HasPrecision(18, 2);
        b.Entity<Coupon>().HasIndex(c => c.Code).IsUnique();

        b.Entity<VariantAttribute>().HasOne(v => v.ProductVariant).WithMany(pv => pv.Attributes)
            .HasForeignKey(v => v.ProductVariantId).OnDelete(DeleteBehavior.Cascade);
        b.Entity<VariantAttribute>().HasOne(v => v.AttributeDefinition).WithMany()
            .HasForeignKey(v => v.AttributeDefinitionId).OnDelete(DeleteBehavior.Restrict);
        b.Entity<VariantAttribute>().HasOne(v => v.AttributeValue).WithMany()
            .HasForeignKey(v => v.AttributeValueId).OnDelete(DeleteBehavior.Restrict);

        b.Entity<ProductAttribute>().HasOne(pa => pa.Product).WithMany(p => p.Attributes)
            .HasForeignKey(pa => pa.ProductId).OnDelete(DeleteBehavior.Cascade);

        b.Entity<CartItem>().HasOne(c => c.User).WithMany(u => u.CartItems)
            .HasForeignKey(c => c.UserId).OnDelete(DeleteBehavior.Cascade);
        b.Entity<WishlistItem>().HasOne(w => w.User).WithMany(u => u.Wishlist)
            .HasForeignKey(w => w.UserId).OnDelete(DeleteBehavior.Cascade);

        b.Entity<Review>().HasOne(r => r.User).WithMany(u => u.Reviews)
            .HasForeignKey(r => r.UserId).OnDelete(DeleteBehavior.Cascade);
        b.Entity<Review>().HasOne(r => r.Product).WithMany(p => p.Reviews)
            .HasForeignKey(r => r.ProductId).OnDelete(DeleteBehavior.Cascade);

        b.Entity<ProductModerationHistory>().HasOne(m => m.Product).WithMany()
            .HasForeignKey(m => m.ProductId).OnDelete(DeleteBehavior.Cascade);

        b.Entity<BlogPost>().HasOne(bp => bp.Category).WithMany(bc => bc.Posts)
            .HasForeignKey(bp => bp.CategoryId).OnDelete(DeleteBehavior.SetNull);
    }
}
