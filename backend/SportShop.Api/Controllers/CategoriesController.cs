using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SportShop.Api.Data;
using SportShop.Api.Dtos;

namespace SportShop.Api.Controllers;

[ApiController, Route("api/categories")]
public class CategoriesController(AppDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<List<CategoryDto>> List() =>
        await db.Categories.AsNoTracking().OrderBy(c => c.Id)
            .Select(c => new CategoryDto(c.Id, c.Name, c.Products.Count)).ToListAsync();
}
