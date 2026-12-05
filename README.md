# SPORTSHOP — веб-застосунок магазину спортивних товарів

Курсова робота. Стек згідно з ТЗ: **React + TypeScript** (клієнт), **C# / ASP.NET Core Web API (.NET 8)** (сервер),
**Microsoft SQL Server + Entity Framework Core** (БД), обмін даними — **REST API / JSON (UTF-8)**, розгортання — **Docker**.

## Структура репозиторію

```
sportshop/
├── backend/SportShop.Api/        # серверна частина (ASP.NET Core Web API)
│   ├── Controllers/              # REST-ендпоінти: Auth, Profile, Categories, Products, Orders, Admin
│   ├── Models/Entities.cs        # сутності БД: User, Category, Product, Order, OrderItem
│   ├── Data/                     # AppDbContext (EF Core) і початкові дані (DbSeeder)
│   ├── Dtos/Dtos.cs              # моделі запитів/відповідей + валідація
│   ├── Services/                 # JWT-токени, мапінг сутностей у DTO
│   ├── Program.cs                # налаштування застосунку (JWT, CORS, обробка помилок, ініціалізація БД)
│   ├── appsettings.json          # рядок підключення до БД, ключ JWT, дані адміністратора
│   └── Dockerfile
├── frontend/                     # клієнтська частина (React + TypeScript + Vite)
│   ├── src/api.ts                # обгортка над fetch (токен, обробка помилок)
│   ├── src/auth.tsx, cart.tsx    # стан авторизації та кошика
│   ├── src/pages/                # Shop (головна, каталог, товар), Checkout, Account, Admin
│   ├── src/components/           # Layout, RequireAuth
│   ├── nginx.conf, Dockerfile
├── docker-compose.yml            # БД + API + веб-клієнт
└── README.md
```

## Що потрібно встановити

| Інструмент | Для чого |
|---|---|
| [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) | збірка і запуск серверної частини |
| [Node.js 20 LTS](https://nodejs.org) | збірка і запуск клієнта |
| [Docker Desktop](https://www.docker.com/products/docker-desktop) | SQL Server та розгортання |
| [Git](https://git-scm.com) | контроль версій |
| Visual Studio 2022 (сервер) і VS Code (клієнт) | середовища розробки згідно з ТЗ |

## Швидкий запуск (усе в Docker)

```bash
docker compose up --build
```

* Магазин: http://localhost:8080
* API: http://localhost:5000/api/products

Перший запуск триває кілька хвилин (завантаження образів). API чекає, поки SQL Server стартує, сам створює БД і наповнює її товарами.

## Запуск для розробки

1. Підняти тільки базу даних:
   ```bash
   docker compose up -d db
   ```
2. Сервер (http://localhost:5000):
   ```bash
   cd backend/SportShop.Api
   dotnet run
   ```
3. Клієнт (http://localhost:5173, запити `/api` проксуються на сервер):
   ```bash
   cd frontend
   npm install
   npm run dev
   ```

Без Docker можна використати LocalDB: у `appsettings.json` замінити рядок підключення на
`Server=(localdb)\\MSSQLLocalDB;Database=SportShop;Trusted_Connection=True;TrustServerCertificate=True`.

## Облікові записи за замовчуванням

| Роль | Email | Пароль |
|---|---|---|
| Адміністратор | admin@sportshop.com | Admin123! |

Звичайних користувачів створює реєстрація на сайті. Адмін-панель: http://localhost:8080/admin (або :5173/admin).

## Міграції EF Core (необов'язково)

За замовчуванням схема БД створюється з моделей (`EnsureCreated`). Щоб перейти на міграції:

```bash
dotnet tool install --global dotnet-ef
cd backend/SportShop.Api
dotnet ef migrations add InitialCreate
```

Після цього `Program.cs` автоматично застосовуватиме міграції при старті. Після кожної зміни в `Models/Entities.cs`:
`dotnet ef migrations add <НазваЗміни>`.

## REST API

| Метод | Адреса | Доступ | Опис |
|---|---|---|---|
| POST | /api/auth/register, /api/auth/login | всі | реєстрація, вхід (повертає JWT) |
| GET | /api/categories | всі | категорії з кількістю товарів |
| GET | /api/products | всі | каталог: `search, category, brand, size, minPrice, maxPrice, sort, page` |
| GET | /api/products/{id}, /popular, /brands | всі | товар, популярні, бренди |
| GET/PUT | /api/profile | користувач | перегляд і редагування профілю |
| POST | /api/profile/change-password | користувач | зміна пароля |
| POST | /api/orders | користувач | оформлення замовлення (транзакція, перевірка складу) |
| GET | /api/orders/my, /api/orders/{id} | користувач | історія і статус замовлень |
| POST/PUT/DELETE | /api/admin/products, /api/admin/categories | адмін | керування товарами і категоріями |
| GET | /api/admin/users, /api/admin/orders, /api/admin/stats | адмін | користувачі, замовлення, статистика |
| PUT | /api/admin/orders/{id}/status | адмін | зміна статусу замовлення |

## Git: як вести репозиторій

```bash
git init
git add .
git commit -m "chore: структура проєкту"
git branch -M main
git remote add origin https://github.com/<ваш-логін>/sportshop.git
git push -u origin main
```

Рекомендовано коммітити невеликими змістовними частинами (див. історію комітів у повідомленні від асистента) і не додавати в репозиторій `bin/`, `obj/`, `node_modules/`, `dist/` — вони вже в `.gitignore`.
