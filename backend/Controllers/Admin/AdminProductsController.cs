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
[Route("api/admin/products")]
public class AdminProductsController : ControllerBase
{
    private readonly AppDbContext _db;

    public AdminProductsController(AppDbContext db) => _db = db;

    [HttpGet]
    public async Task<ActionResult<PagedResult<ProductListDto>>> GetAll(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] string? search = null,
        [FromQuery] int? categoryId = null,
        [FromQuery] string? status = null)
    {
        page = page < 1 ? 1 : page;
        pageSize = pageSize is < 1 or > 50 ? 10 : pageSize;

        var query = _db.Products.AsNoTracking().Include(p => p.Category).AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(p => p.Name.Contains(term));
        }

        if (categoryId is > 0)
            query = query.Where(p => p.CategoryId == categoryId);

        if (status == "active")
            query = query.Where(p => p.IsActive);
        else if (status == "inactive")
            query = query.Where(p => !p.IsActive);
        else if (status == "out-of-stock")
            query = query.Where(p => p.Stock == 0);

        var total = await query.CountAsync();
        var items = await query
            .OrderByDescending(p => p.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return Ok(PagedResult<ProductListDto>.Create(
            items.Select(p => p.ToListDto()).ToList(), total, page, pageSize));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ProductListDto>> GetById(int id)
    {
        var product = await _db.Products.AsNoTracking()
            .Include(p => p.Category)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (product is null)
            return NotFound(new { message = "محصول یافت نشد." });

        return Ok(new
        {
            product.Id,
            product.Name,
            product.Slug,
            product.ShortDescription,
            product.Description,
            product.Price,
            product.DiscountPrice,
            product.Stock,
            product.ImageUrl,
            product.IsActive,
            product.IsFeatured,
            product.CategoryId,
            CategoryName = product.Category?.Name,
            product.CreatedAt
        });
    }

    [HttpPost]
    public async Task<ActionResult<ProductListDto>> Create([FromBody] ProductUpsertRequest request)
    {
        if (!await _db.Categories.AnyAsync(c => c.Id == request.CategoryId))
            return BadRequest(new { message = "دسته‌بندی انتخاب‌شده معتبر نیست." });

        if (request.DiscountPrice.HasValue && request.DiscountPrice.Value >= request.Price)
            return BadRequest(new { message = "قیمت با تخفیف باید کمتر از قیمت اصلی باشد." });

        var product = new Product
        {
            Name = request.Name.Trim(),
            Slug = await BuildUniqueSlugAsync(request.Slug ?? request.Name),
            ShortDescription = request.ShortDescription?.Trim(),
            Description = request.Description?.Trim(),
            Price = request.Price,
            DiscountPrice = request.DiscountPrice,
            Stock = request.Stock,
            ImageUrl = request.ImageUrl?.Trim(),
            IsActive = request.IsActive,
            IsFeatured = request.IsFeatured,
            CategoryId = request.CategoryId,
            CreatedAt = DateTime.UtcNow
        };

        _db.Products.Add(product);
        await _db.SaveChangesAsync();

        var created = await _db.Products.AsNoTracking().Include(p => p.Category).FirstAsync(p => p.Id == product.Id);
        return Ok(created.ToListDto());
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<ProductListDto>> Update(int id, [FromBody] ProductUpsertRequest request)
    {
        var product = await _db.Products.FirstOrDefaultAsync(p => p.Id == id);
        if (product is null)
            return NotFound(new { message = "محصول یافت نشد." });

        if (!await _db.Categories.AnyAsync(c => c.Id == request.CategoryId))
            return BadRequest(new { message = "دسته‌بندی انتخاب‌شده معتبر نیست." });

        if (request.DiscountPrice.HasValue && request.DiscountPrice.Value >= request.Price)
            return BadRequest(new { message = "قیمت با تخفیف باید کمتر از قیمت اصلی باشد." });

        product.Name = request.Name.Trim();
        product.Slug = await BuildUniqueSlugAsync(request.Slug ?? request.Name, product.Id);
        product.ShortDescription = request.ShortDescription?.Trim();
        product.Description = request.Description?.Trim();
        product.Price = request.Price;
        product.DiscountPrice = request.DiscountPrice;
        product.Stock = request.Stock;
        product.ImageUrl = request.ImageUrl?.Trim();
        product.IsActive = request.IsActive;
        product.IsFeatured = request.IsFeatured;
        product.CategoryId = request.CategoryId;

        await _db.SaveChangesAsync();

        var updated = await _db.Products.AsNoTracking().Include(p => p.Category).FirstAsync(p => p.Id == product.Id);
        return Ok(updated.ToListDto());
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var product = await _db.Products.FirstOrDefaultAsync(p => p.Id == id);
        if (product is null)
            return NotFound(new { message = "محصول یافت نشد." });

        _db.Products.Remove(product);
        await _db.SaveChangesAsync();

        return Ok(new { message = "محصول حذف شد." });
    }

    private async Task<string> BuildUniqueSlugAsync(string source, int? currentId = null)
    {
        var baseSlug = SlugHelper.Create(source, "product");
        var slug = baseSlug;
        var counter = 2;

        while (await _db.Products.AnyAsync(p => p.Slug == slug && p.Id != currentId))
        {
            slug = $"{baseSlug}-{counter++}";
        }

        return slug;
    }
}
