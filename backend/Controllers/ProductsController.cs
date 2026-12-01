using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Shop.Api.Data;
using Shop.Api.Dtos;
using Shop.Api.Services;

namespace Shop.Api.Controllers;

[ApiController]
[Route("api/products")]
public class ProductsController : ControllerBase
{
    private readonly AppDbContext _db;

    public ProductsController(AppDbContext db) => _db = db;

    [HttpGet]
    public async Task<ActionResult<PagedResult<ProductListDto>>> GetAll([FromQuery] ProductQuery query)
    {
        var page = query.Page < 1 ? 1 : query.Page;
        var pageSize = query.PageSize is < 1 or > 48 ? 12 : query.PageSize;

        var products = _db.Products.AsNoTracking()
            .Include(p => p.Category)
            .Where(p => p.IsActive);

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var term = query.Search.Trim();
            products = products.Where(p =>
                p.Name.Contains(term) ||
                (p.ShortDescription != null && p.ShortDescription.Contains(term)));
        }

        if (!string.IsNullOrWhiteSpace(query.Category) && query.Category != "all")
            products = products.Where(p => p.Category!.Slug == query.Category);

        if (query.MinPrice.HasValue)
            products = products.Where(p => (p.DiscountPrice ?? p.Price) >= query.MinPrice.Value);

        if (query.MaxPrice.HasValue)
            products = products.Where(p => (p.DiscountPrice ?? p.Price) <= query.MaxPrice.Value);

        if (query.InStock == true)
            products = products.Where(p => p.Stock > 0);
        else if (query.InStock == false)
            products = products.Where(p => p.Stock == 0);

        products = query.Sort switch
        {
            "price-asc" => products.OrderBy(p => p.DiscountPrice ?? p.Price),
            "price-desc" => products.OrderByDescending(p => p.DiscountPrice ?? p.Price),
            "name" => products.OrderBy(p => p.Name),
            "popular" => products.OrderByDescending(p => p.Stock).ThenByDescending(p => p.CreatedAt),
            _ => products.OrderByDescending(p => p.CreatedAt)
        };

        var total = await products.CountAsync();
        var items = await products
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return Ok(PagedResult<ProductListDto>.Create(
            items.Select(p => p.ToListDto()).ToList(), total, page, pageSize));
    }

    [HttpGet("featured")]
    public async Task<ActionResult<List<ProductListDto>>> GetFeatured([FromQuery] int take = 8)
    {
        take = take is < 1 or > 24 ? 8 : take;

        var items = await _db.Products.AsNoTracking()
            .Include(p => p.Category)
            .Where(p => p.IsActive && p.IsFeatured)
            .OrderByDescending(p => p.CreatedAt)
            .Take(take)
            .ToListAsync();

        return Ok(items.Select(p => p.ToListDto()).ToList());
    }

    [HttpGet("latest")]
    public async Task<ActionResult<List<ProductListDto>>> GetLatest([FromQuery] int take = 8)
    {
        take = take is < 1 or > 24 ? 8 : take;

        var items = await _db.Products.AsNoTracking()
            .Include(p => p.Category)
            .Where(p => p.IsActive)
            .OrderByDescending(p => p.CreatedAt)
            .Take(take)
            .ToListAsync();

        return Ok(items.Select(p => p.ToListDto()).ToList());
    }

    [HttpGet("{key}")]
    public async Task<ActionResult<ProductDetailDto>> GetOne(string key)
    {
        var query = _db.Products.AsNoTracking().Include(p => p.Category).AsQueryable();

        var product = int.TryParse(key, out var id)
            ? await query.FirstOrDefaultAsync(p => p.Id == id)
            : await query.FirstOrDefaultAsync(p => p.Slug == key);

        if (product is null || !product.IsActive)
            return NotFound(new { message = "محصول مورد نظر یافت نشد." });

        var detail = new ProductDetailDto
        {
            Id = product.Id,
            Name = product.Name,
            Slug = product.Slug,
            ShortDescription = product.ShortDescription,
            Description = product.Description,
            Price = product.Price,
            DiscountPrice = product.DiscountPrice,
            FinalPrice = product.FinalPrice,
            DiscountPercent = product.DiscountPercent,
            Stock = product.Stock,
            ImageUrl = product.ImageUrl,
            IsActive = product.IsActive,
            IsFeatured = product.IsFeatured,
            CategoryId = product.CategoryId,
            CategoryName = product.Category?.Name ?? string.Empty,
            CategorySlug = product.Category?.Slug ?? string.Empty,
            CreatedAt = product.CreatedAt
        };

        var related = await _db.Products.AsNoTracking()
            .Include(p => p.Category)
            .Where(p => p.IsActive && p.CategoryId == product.CategoryId && p.Id != product.Id)
            .OrderByDescending(p => p.CreatedAt)
            .Take(4)
            .ToListAsync();

        detail.Related = related.Select(p => p.ToListDto()).ToList();

        return Ok(detail);
    }
}
