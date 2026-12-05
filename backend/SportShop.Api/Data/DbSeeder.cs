using SportShop.Api.Models;

namespace SportShop.Api.Data;

public static class DbSeeder
{
    public static void Seed(AppDbContext db, IConfiguration cfg)
    {
        if (!db.Users.Any())
        {
            db.Users.Add(new User
            {
                Email = (cfg["Admin:Email"] ?? "admin@sportshop.com").ToLowerInvariant(),
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(cfg["Admin:Password"] ?? "Admin123!"),
                FirstName = "Адміністратор",
                LastName = "Магазину",
                Phone = "+380000000000",
                Role = "Admin"
            });
            db.SaveChanges();
        }

        if (db.Categories.Any()) return;

        var cats = new[] { "Взуття", "Одяг", "Інвентар", "Аксесуари" }.Select(n => new Category { Name = n }).ToList();
        db.Categories.AddRange(cats);
        db.SaveChanges();
        int Cat(string name) => cats.First(c => c.Name == name).Id;

        Product P(string name, string brand, string cat, decimal price, int stock, string img, string sizes, string colors,
                  string desc, string chars, double rating, int reviews, bool popular) => new()
        {
            Name = name, Brand = brand, CategoryId = Cat(cat), Price = price, Stock = stock, Image = img,
            Sizes = sizes, Colors = colors, Description = desc, Characteristics = chars,
            Rating = rating, ReviewsCount = reviews, IsPopular = popular
        };

        db.Products.AddRange(
            P("Nike Air Max 270", "Nike", "Взуття", 4999, 25, "👟", "40,41,42,43,44", "Чорний,Білий",
              "Легкі чоловічі кросівки для щоденних тренувань, активного відпочинку та міських прогулянок. Амортизація Air Max у п'ятці.",
              "Бренд=Nike\nТип=Кросівки\nМатеріал=Текстиль\nСезон=Демісезон", 4.8, 124, true),
            P("Adidas Training T-Shirt", "Adidas", "Одяг", 1299, 60, "👕", "S,M,L,XL", "Червоний,Білий",
              "Дихаюча футболка для тренувань із тканини, що швидко відводить вологу.",
              "Бренд=Adidas\nТип=Футболка\nМатеріал=Поліестер\nПосадка=Звичайна", 4.7, 87, true),
            P("Adidas Ultraboost 21", "Adidas", "Взуття", 5499, 18, "👟", "40,41,42,43,44,45", "Сірий,Чорний",
              "Бігові кросівки з підошвою Boost для максимального повернення енергії.",
              "Бренд=Adidas\nТип=Бігові кросівки\nМатеріал=Primeknit\nСезон=Літо", 4.9, 203, true),
            P("Гантелі 2 × 10 кг", "Gymtek", "Інвентар", 1850, 30, "🏋️", "", "",
              "Пара розбірних гантелей із нековзною ручкою для домашніх тренувань.",
              "Бренд=Gymtek\nВага=2 × 10 кг\nМатеріал=Сталь, гума", 4.6, 54, true),
            P("Puma Sport Shorts", "Puma", "Одяг", 999, 45, "🩳", "S,M,L,XL", "Жовтий,Чорний",
              "Легкі спортивні шорти з внутрішнім шнурком та кишенями на блискавках.",
              "Бренд=Puma\nТип=Шорти\nМатеріал=Поліестер", 4.5, 41, false),
            P("Nike Sports Backpack", "Nike", "Аксесуари", 2199, 20, "🎒", "", "Чорний,Синій",
              "Місткий рюкзак із відділенням для ноутбука та окремою кишенею для взуття.",
              "Бренд=Nike\nОб'єм=26 л\nМатеріал=Нейлон", 4.7, 66, true),
            P("Килимок для йоги", "Reebok", "Інвентар", 790, 40, "🧘", "", "Фіолетовий,Зелений",
              "Нековзний килимок товщиною 6 мм для йоги та фітнесу.",
              "Бренд=Reebok\nТовщина=6 мм\nМатеріал=ПВХ", 4.4, 38, false),
            P("Футбольний м'яч Adidas", "Adidas", "Інвентар", 1450, 35, "⚽", "", "Білий",
              "Тренувальний м'яч розміру 5 з міцним зовнішнім покриттям.",
              "Бренд=Adidas\nРозмір=5\nМатеріал=Синтетична шкіра", 4.6, 72, false),
            P("Спортивна пляшка 750 мл", "Under Armour", "Аксесуари", 399, 100, "🥤", "", "Чорний,Синій",
              "Герметична пляшка з клапаном для пиття під час тренувань.",
              "Бренд=Under Armour\nОб'єм=750 мл\nМатеріал=Тритан", 4.3, 29, false),
            P("Худі Puma Essentials", "Puma", "Одяг", 2399, 28, "🧥", "S,M,L,XL", "Сірий,Чорний",
              "Тепле худі з капюшоном із м'якого флісу всередині.",
              "Бренд=Puma\nТип=Худі\nМатеріал=Бавовна, поліестер", 4.8, 95, false),
            P("Скакалка швидкісна", "Domyos", "Інвентар", 299, 80, "🪢", "", "Чорний",
              "Швидкісна скакалка з підшипниками та регульованою довжиною троса.",
              "Бренд=Domyos\nДовжина=3 м\nТип=Швидкісна", 4.2, 17, false),
            P("Шкарпетки для бігу (3 пари)", "Nike", "Аксесуари", 549, 70, "🧦", "S,M,L", "Білий,Чорний",
              "Набір бігових шкарпеток із підтримкою склепіння стопи.",
              "Бренд=Nike\nКількість=3 пари\nМатеріал=Бавовна, еластан", 4.5, 33, false),
            P("Puma RS-X", "Puma", "Взуття", 4299, 22, "👟", "40,41,42,43,44", "Білий,Червоний",
              "Масивні кросівки в ретро-стилі для міського повсякдення.",
              "Бренд=Puma\nТип=Кросівки\nМатеріал=Текстиль, синтетика", 4.4, 48, false)
        );
        db.SaveChanges();
    }
}
