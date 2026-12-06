using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SportShop.Api.Data;
using SportShop.Api.Dtos;
using SportShop.Api.Models;

namespace SportShop.Api.Controllers;

[ApiController]
[Route("api/categories")]
public class CategoriesController(AppDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<CategoryDto>>> GetAll()
    {
        var cats = await db.Categories.Include(c => c.Products).ToListAsync();
        return cats.Select(c => new CategoryDto(c.Id, c.Name, c.Slug, c.ParentId, c.Products.Count)).ToList();
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<ActionResult<CategoryDto>> Create(CreateCategoryDto dto)
    {
        var c = new Category { Name = dto.Name, Slug = dto.Name.ToLower().Replace(" ", "-"), ParentId = dto.ParentId };
        db.Categories.Add(c);
        await db.SaveChangesAsync();
        return new CategoryDto(c.Id, c.Name, c.Slug, c.ParentId, 0);
    }

    [Authorize(Roles = "Admin")]
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, CreateCategoryDto dto)
    {
        var c = await db.Categories.FindAsync(id);
        if (c is null) return NotFound();
        c.Name = dto.Name;
        c.Slug = dto.Name.ToLower().Replace(" ", "-");
        c.ParentId = dto.ParentId;
        await db.SaveChangesAsync();
        return NoContent();
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var c = await db.Categories.FindAsync(id);
        if (c is null) return NotFound();
        db.Categories.Remove(c);
        await db.SaveChangesAsync();
        return NoContent();
    }
}

[ApiController]
[Route("api/brands")]
public class BrandsController(AppDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<BrandDto>>> GetAll() =>
        await db.Brands.Select(b => new BrandDto(b.Id, b.Name)).ToListAsync();

    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<ActionResult<BrandDto>> Create(CreateBrandDto dto)
    {
        var b = new Brand { Name = dto.Name };
        db.Brands.Add(b);
        await db.SaveChangesAsync();
        return new BrandDto(b.Id, b.Name);
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var b = await db.Brands.FindAsync(id);
        if (b is null) return NotFound();
        db.Brands.Remove(b);
        await db.SaveChangesAsync();
        return NoContent();
    }
}
