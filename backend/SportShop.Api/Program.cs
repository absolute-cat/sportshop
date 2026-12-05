using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using SportShop.Api.Data;
using SportShop.Api.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(o =>
    o.UseSqlServer(builder.Configuration.GetConnectionString("Default")));
builder.Services.AddScoped<TokenService>();
builder.Services.AddControllers();

var jwt = builder.Configuration.GetSection("Jwt");
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(o =>
{
    o.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = jwt["Issuer"],
        ValidAudience = jwt["Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt["Key"]!)),
        ClockSkew = TimeSpan.FromMinutes(1)
    };
});
builder.Services.AddAuthorization();

// CORS потрібен лише коли фронтенд відкривається напряму (не через проксі Vite / nginx)
builder.Services.AddCors(o => o.AddDefaultPolicy(p =>
    p.WithOrigins("http://localhost:5173", "http://localhost:8080").AllowAnyHeader().AllowAnyMethod()));

var app = builder.Build();

// Єдиний формат відповіді при неочікуваних помилках сервера
app.UseExceptionHandler(a => a.Run(async ctx =>
{
    ctx.Response.StatusCode = 500;
    await ctx.Response.WriteAsJsonAsync(new { message = "Внутрішня помилка сервера. Спробуйте пізніше." });
}));

app.UseCors();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

// Створення БД і початкові дані. Повторні спроби — на випадок, якщо SQL Server у Docker ще стартує.
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    for (var attempt = 1; ; attempt++)
    {
        try
        {
            if (db.Database.GetMigrations().Any()) db.Database.Migrate();   // якщо створено міграції
            else db.Database.EnsureCreated();                                // інакше — створити схему з моделей
            DbSeeder.Seed(db, app.Configuration);
            break;
        }
        catch (Exception ex) when (attempt < 20)
        {
            app.Logger.LogWarning("БД недоступна (спроба {Attempt}/20): {Message}", attempt, ex.Message);
            Thread.Sleep(3000);
        }
    }
}

app.Run();
