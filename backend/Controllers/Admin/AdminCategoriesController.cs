using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Shop.Api.Data;
using Shop.Api.Dtos;
using Shop.Api.Models;
using Shop.Api.Services;

namespace Shop.Api.Controllers.Admin;

[ApiController]
[Authorize(Roles = Roles.Admin)]
[Route("api/admin/categories")]
public class AdminCategoriesController : ControllerBase
{
    private readonly AppDbContext _db;

    public AdminCategoriesController(AppDbContext db) => _db = db;

    [HttpGet]
    public async Task<ActionResult<List<CategoryDto>>> GetAll()
    {
        var categories = await _db.Categories.AsNoTracking()
            .OrderBy(c => c.DisplayOrder)
            .Select(c => new CategoryDto
            {
                Id = c.Id,
                Name = c.Name,
                Slug = c.Slug,
                Description = c.Description,
                ImageUrl = c.ImageUrl,
                IsActive = c.IsActive,
                DisplayOrder = c.DisplayOrder,
                ProductCount = c.Products.Count
            })
            .ToListAsync();

        return Ok(categories);
    }

    [HttpPost]
    public async Task<ActionResult<CategoryDto>> Create([FromBody] CategoryUpsertRequest request)
    {
        var category = new Category
        {
            Name = request.Name.Trim(),
            Slug = await BuildUniqueSlugAsync(request.Slug ?? request.Name),
            Description = request.Description?.Trim(),
            ImageUrl = request.ImageUrl?.Trim(),
            IsActive = request.IsActive,
            DisplayOrder = request.DisplayOrder
        };

        _db.Categories.Add(category);
        await _db.SaveChangesAsync();

        return Ok(category.ToDto());
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<CategoryDto>> Update(int id, [FromBody] CategoryUpsertRequest request)
    {
        var category = await _db.Categories.FirstOrDefaultAsync(c => c.Id == id);
        if (category is null)
            return NotFound(new { message = "دسته‌بندی یافت نشد." });

        category.Name = request.Name.Trim();
        category.Slug = await BuildUniqueSlugAsync(request.Slug ?? request.Name, category.Id);
        category.Description = request.Description?.Trim();
        category.ImageUrl = request.ImageUrl?.Trim();
        category.IsActive = request.IsActive;
        category.DisplayOrder = request.DisplayOrder;

        await _db.SaveChangesAsync();

        return Ok(category.ToDto());
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var category = await _db.Categories.FirstOrDefaultAsync(c => c.Id == id);
        if (category is null)
            return NotFound(new { message = "دسته‌بندی یافت نشد." });

        if (await _db.Products.AnyAsync(p => p.CategoryId == id))
            return BadRequest(new { message = "این دسته‌بندی دارای محصول است و قابل حذف نیست." });

        _db.Categories.Remove(category);
        await _db.SaveChangesAsync();

        return Ok(new { message = "دسته‌بندی حذف شد." });
    }

    private async Task<string> BuildUniqueSlugAsync(string source, int? currentId = null)
    {
        var baseSlug = SlugHelper.Create(source, "category");
        var slug = baseSlug;
        var counter = 2;

        while (await _db.Categories.AnyAsync(c => c.Slug == slug && c.Id != currentId))
        {
            slug = $"{baseSlug}-{counter++}";
        }

        return slug;
    }
}
