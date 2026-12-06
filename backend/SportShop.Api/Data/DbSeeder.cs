using Microsoft.EntityFrameworkCore;
using SportShop.Api.Data;
using SportShop.Api.Models;

namespace SportShop.Api.Data;

public static class DbSeeder
{
    public static void Seed(AppDbContext db, IConfiguration config)
    {
        if (db.Users.Any()) return;

        // Admin
        var admin = new User { Email = "admin@sportshop.com", PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin123!"), FirstName = "Адмін", LastName = "Системи", Role = UserRole.Admin };
        var seller = new User { Email = "seller@sportshop.com", PasswordHash = BCrypt.Net.BCrypt.HashPassword("Seller123!"), FirstName = "Продавець", LastName = "Тестовий", Role = UserRole.Seller };
        var customer = new User { Email = "customer@sportshop.com", PasswordHash = BCrypt.Net.BCrypt.HashPassword("Customer123!"), FirstName = "Іван", LastName = "Покупець", Phone = "+380501234567", Role = UserRole.Customer };
        db.Users.AddRange(admin, seller, customer);

        // Categories
        var catNames = new[] { "Спортивне харчування", "Спортивний одяг", "Спортивне взуття", "Спортивний інвентар", "Аксесуари" };
        var cats = catNames.Select(n => new Category { Name = n, Slug = n.ToLower().Replace(" ", "-") }).ToList();
        db.Categories.AddRange(cats);
        db.SaveChanges();

        // Subcategories
        var sub = new List<Category>();
        var subs = new Dictionary<string, string[]> {
            {"Спортивне харчування", new[]{"Протеїни","Гейнери","Амінокислоти","Креатин","Вітаміни"}},
            {"Спортивний одяг", new[]{"Футболки","Шорти","Легінси","Кофти","Куртки"}},
            {"Спортивне взуття", new[]{"Кросівки","Кеди","Сліпони"}},
            {"Спортивний інвентар", new[]{"Гантелі","Скакалки","Килимки","Еспандери"}},
            {"Аксесуари", new[]{"Рукавички","Пояси","Сумки","Шейкери"}},
        };
        foreach (var c in cats)
        {
            if (subs.TryGetValue(c.Name, out var arr))
                foreach (var s in arr) sub.Add(new Category { Name = s, Slug = s.ToLower().Replace(" ", "-"), ParentId = c.Id });
        }
        db.Categories.AddRange(sub);
        db.SaveChanges();
        var allCats = db.Categories.ToList();

        // Brands
        var brandNames = new[] { "Optimum Nutrition", "MyProtein", "Dymatize", "BSN", "Under Armour", "Nike", "Adidas", "Puma", "Reebok", "GymBeam", "Scitec", "BioTech", "MuscleTech", "KFD", "Olimp" };
        var brands = brandNames.Select(n => new Brand { Name = n }).ToList();
        db.Brands.AddRange(brands);
        db.SaveChanges();

        // Attribute definitions
        var attrs = new[] { "Смак", "Вага", "Розмір", "Колір", "Матеріал", "Тип" };
        var attrDefs = attrs.Select(n => new AttributeDefinition { Name = n, DataType = "string", IsFilterable = true }).ToList();
        db.AttributeDefinitions.AddRange(attrDefs);
        db.SaveChanges();

        // Helper to get attr value
        Func<string, int, AttributeValue> getOrCreateVal = (val, defId) =>
        {
            var existing = db.AttributeValues.FirstOrDefault(v => v.AttributeDefinitionId == defId && v.Value == val);
            if (existing != null) return existing;
            var nv = new AttributeValue { AttributeDefinitionId = defId, Value = val };
            db.AttributeValues.Add(nv);
            db.SaveChanges();
            return nv;
        };

        var rnd = new Random(42);
        var proteinCat = allCats.First(c => c.Name == "Протеїни");
        var tshirtCat = allCats.First(c => c.Name == "Футболки");
        var shoeCat = allCats.First(c => c.Name == "Кросівки");

        // Seed products
        var productImages = new[] {
            "https://images.unsplash.com/photo-1593095948071-474c5cc2989d?w=600",
            "https://images.unsplash.com/photo-1571019613454-1cb2f99b2d8b?w=600",
            "https://images.unsplash.com/photo-1517836357463-d25dfeac3438?w=600",
            "https://images.unsplash.com/photo-1581009146145-b5ef050c2e1e?w=600",
            "https://images.unsplash.com/photo-1556817411-31ae72fa3ea0?w=600",
            "https://images.unsplash.com/photo-1606107557195-0e29a4b5b4aa?w=600",
        };

        for (int i = 0; i < 60; i++)
        {
            Category cat;
            if (i < 25) cat = proteinCat;
            else if (i < 40) cat = tshirtCat;
            else if (i < 50) cat = shoeCat;
            else cat = allCats[rnd.Next(allCats.Count)];

            var brand = brands[rnd.Next(brands.Count)];
            var price = Math.Round((decimal)(rnd.Next(200, 3000) + rnd.NextDouble() * 50), 2);
            var hasSale = rnd.NextDouble() < 0.3;
            var p = new Product
            {
                Name = $"Товар {i + 1} {cat.Name}",
                Description = $"Якісний товар для спорту. Категорія: {cat.Name}. Бренд: {brand.Name}.",
                CategoryId = cat.Id,
                BrandId = brand.Id,
                SellerId = seller.Id,
                Price = price,
                SalePrice = hasSale ? Math.Round(price * 0.85m, 2) : null,
                Rating = Math.Round(3 + rnd.NextDouble() * 2, 1),
                ReviewsCount = rnd.Next(0, 50),
                IsPopular = rnd.NextDouble() < 0.2,
                IsNew = rnd.NextDouble() < 0.25,
                IsHit = rnd.NextDouble() < 0.15,
                Status = ProductStatus.Published,
                CreatedAt = DateTime.UtcNow.AddDays(-rnd.Next(0, 180)),
            };
            p.Images.Add(new ProductImage { Url = productImages[rnd.Next(productImages.Length)], SortOrder = 0 });

            // Variants
            if (cat.Name == "Протеїни")
            {
                var flavors = new[] { "Шоколад", "Ваніль", "Полуниця" };
                var weights = new[] { "500 г", "1 кг", "2 кг" };
                foreach (var f in flavors)
                    foreach (var w in weights)
                    {
                        var v = new ProductVariant { Sku = $"SKU-{i}-{f}-{w}", Price = price, SalePrice = p.SalePrice, Stock = rnd.Next(0, 30), IsActive = true };
                        var fv = getOrCreateVal(f, attrDefs.First(a => a.Name == "Смак").Id);
                        var wv = getOrCreateVal(w, attrDefs.First(a => a.Name == "Вага").Id);
                        v.Attributes.Add(new VariantAttribute { AttributeDefinitionId = fv.AttributeDefinitionId, AttributeValueId = fv.Id });
                        v.Attributes.Add(new VariantAttribute { AttributeDefinitionId = wv.AttributeDefinitionId, AttributeValueId = wv.Id });
                        p.Variants.Add(v);
                    }
            }
            else if (cat.Name == "Футболки")
            {
                var sizes = new[] { "S", "M", "L", "XL" };
                var colors = new[] { "Чорний", "Білий", "Сірий" };
                foreach (var s in sizes)
                    foreach (var c in colors)
                    {
                        var v = new ProductVariant { Sku = $"SKU-{i}-{s}-{c}", Price = price, SalePrice = p.SalePrice, Stock = rnd.Next(0, 20), IsActive = true };
                        var sv = getOrCreateVal(s, attrDefs.First(a => a.Name == "Розмір").Id);
                        var cv = getOrCreateVal(c, attrDefs.First(a => a.Name == "Колір").Id);
                        v.Attributes.Add(new VariantAttribute { AttributeDefinitionId = sv.AttributeDefinitionId, AttributeValueId = sv.Id });
                        v.Attributes.Add(new VariantAttribute { AttributeDefinitionId = cv.AttributeDefinitionId, AttributeValueId = cv.Id });
                        p.Variants.Add(v);
                    }
            }
            else
            {
                p.Variants.Add(new ProductVariant { Sku = $"SKU-{i}", Price = price, SalePrice = p.SalePrice, Stock = rnd.Next(5, 50), IsActive = true });
            }

            db.Products.Add(p);
        }
        db.SaveChanges();

        // Banners
        db.Banners.AddRange(
            new Banner { Title = "Знижки до -30%", Subtitle = "На спортивне харчування", ImageUrl = "https://images.unsplash.com/photo-1534438327276-14e5300c3a48?w=1200", LinkUrl = "/catalog", SortOrder = 1, IsActive = true },
            new Banner { Title = "Новинки сезону", Subtitle = "Спортивний одяг 2026", ImageUrl = "https://images.unsplash.com/photo-1556817411-31ae72fa3ea0?w=1200", LinkUrl = "/catalog", SortOrder = 2, IsActive = true }
        );

        // Blog categories & posts
        var bc = new BlogCategory { Name = "Спортивне харчування" };
        db.BlogCategories.Add(bc);
        db.SaveChanges();
        db.BlogPosts.AddRange(
            new BlogPost { Title = "Як обрати протеїн", Summary = "Поради щодо вибору протеїну для початківців", Content = "Повний текст статті...", ImageUrl = "https://images.unsplash.com/photo-1593095948071-474c5cc2989d?w=800", CategoryId = bc.Id, IsPublished = true },
            new BlogPost { Title = "Тренування вдома", Summary = "Ефективні вправи без обладнання", Content = "Повний текст...", ImageUrl = "https://images.unsplash.com/photo-1517836357463-d25dfeac3438?w=800", CategoryId = bc.Id, IsPublished = true }
        );

        // Coupons
        db.Coupons.AddRange(
            new Coupon { Code = "SPORT10", Type = DiscountType.Percent, Value = 10, MinOrderAmount = 500, StartDate = DateTime.UtcNow.AddDays(-10), EndDate = DateTime.UtcNow.AddDays(30), MaxUses = 100, MaxUsesPerUser = 1, IsActive = true },
            new Coupon { Code = "SAVE100", Type = DiscountType.Fixed, Value = 100, MinOrderAmount = 1000, StartDate = DateTime.UtcNow.AddDays(-10), EndDate = DateTime.UtcNow.AddDays(30), IsActive = true }
        );

        db.SaveChanges();
    }
}
