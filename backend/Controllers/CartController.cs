using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Shop.Api.Data;
using Shop.Api.Dtos;
using Shop.Api.Models;
using Shop.Api.Services;

namespace Shop.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/cart")]
public class CartController : ControllerBase
{
    private readonly AppDbContext _db;

    public CartController(AppDbContext db) => _db = db;

    [HttpGet]
    public async Task<ActionResult<CartDto>> GetCart()
    {
        var userId = User.GetUserId();
        var items = await _db.CartItems
            .AsNoTracking()
            .Include(i => i.Product).ThenInclude(p => p!.Category)
            .Where(i => i.UserId == userId)
            .OrderBy(i => i.CreatedAt)
            .ToListAsync();

        return Ok(BuildCart(items));
    }

    [HttpPost]
    public async Task<ActionResult<CartDto>> Add([FromBody] AddToCartRequest request)
    {
        var userId = User.GetUserId();
        var product = await _db.Products.FirstOrDefaultAsync(p => p.Id == request.ProductId && p.IsActive);

        if (product is null)
            return NotFound(new { message = "محصول یافت نشد." });

        if (product.Stock <= 0)
            return BadRequest(new { message = "این محصول در حال حاضر موجود نیست." });

        var item = await _db.CartItems.FirstOrDefaultAsync(i => i.UserId == userId && i.ProductId == product.Id);

        if (item is null)
        {
            item = new CartItem
            {
                UserId = userId,
                ProductId = product.Id,
                Quantity = Math.Min(request.Quantity, product.Stock)
            };
            _db.CartItems.Add(item);
        }
        else
        {
            item.Quantity = Math.Min(item.Quantity + request.Quantity, product.Stock);
        }

        await _db.SaveChangesAsync();

        return Ok(await LoadCartAsync(userId));
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<CartDto>> Update(int id, [FromBody] UpdateCartItemRequest request)
    {
        var userId = User.GetUserId();
        var item = await _db.CartItems.Include(i => i.Product)
            .FirstOrDefaultAsync(i => i.Id == id && i.UserId == userId);

        if (item is null)
            return NotFound(new { message = "آیتم سبد خرید یافت نشد." });

        if (request.Quantity <= 0)
        {
            _db.CartItems.Remove(item);
        }
        else
        {
            var stock = item.Product?.Stock ?? 0;
            if (stock <= 0)
                return BadRequest(new { message = "این محصول موجود نیست." });

            item.Quantity = Math.Min(request.Quantity, stock);
        }

        await _db.SaveChangesAsync();

        return Ok(await LoadCartAsync(userId));
    }

    [HttpDelete("{id:int}")]
    public async Task<ActionResult<CartDto>> Remove(int id)
    {
        var userId = User.GetUserId();
        var item = await _db.CartItems.FirstOrDefaultAsync(i => i.Id == id && i.UserId == userId);

        if (item is not null)
        {
            _db.CartItems.Remove(item);
            await _db.SaveChangesAsync();
        }

        return Ok(await LoadCartAsync(userId));
    }

    [HttpDelete]
    public async Task<ActionResult<CartDto>> Clear()
    {
        var userId = User.GetUserId();
        var items = await _db.CartItems.Where(i => i.UserId == userId).ToListAsync();
        _db.CartItems.RemoveRange(items);
        await _db.SaveChangesAsync();

        return Ok(new CartDto());
    }

    /// <summary>ادغام سبد خرید مهمان (ذخیره‌شده در مرورگر) با سبد سرور پس از ورود.</summary>
    [HttpPost("merge")]
    public async Task<ActionResult<CartDto>> Merge([FromBody] MergeCartRequest request)
    {
        var userId = User.GetUserId();
        if (request.Items.Count == 0)
            return Ok(await LoadCartAsync(userId));

        var productIds = request.Items.Select(i => i.ProductId).Distinct().ToList();
        var products = await _db.Products
            .Where(p => productIds.Contains(p.Id) && p.IsActive && p.Stock > 0)
            .ToDictionaryAsync(p => p.Id);

        var existing = await _db.CartItems.Where(i => i.UserId == userId).ToListAsync();

        foreach (var guestItem in request.Items)
        {
            if (!products.TryGetValue(guestItem.ProductId, out var product))
                continue;

            var current = existing.FirstOrDefault(i => i.ProductId == product.Id);
            var desired = (current?.Quantity ?? 0) + Math.Max(guestItem.Quantity, 1);

            if (current is null)
            {
                current = new CartItem { UserId = userId, ProductId = product.Id };
                _db.CartItems.Add(current);
            }

            current.Quantity = Math.Min(desired, product.Stock);
        }

        await _db.SaveChangesAsync();

        return Ok(await LoadCartAsync(userId));
    }

    private async Task<CartDto> LoadCartAsync(int userId)
    {
        var items = await _db.CartItems
            .AsNoTracking()
            .Include(i => i.Product).ThenInclude(p => p!.Category)
            .Where(i => i.UserId == userId)
            .OrderBy(i => i.CreatedAt)
            .ToListAsync();

        return BuildCart(items);
    }

    private static CartDto BuildCart(List<CartItem> items)
    {
        var cart = new CartDto();
        foreach (var item in items.Where(i => i.Product is not null))
            cart.Items.Add(item.ToDto());

        return cart;
    }
}
