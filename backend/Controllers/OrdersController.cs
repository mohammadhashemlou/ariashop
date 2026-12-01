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
[Route("api/orders")]
public class OrdersController : ControllerBase
{
    private readonly AppDbContext _db;

    public OrdersController(AppDbContext db) => _db = db;

    [HttpPost]
    public async Task<ActionResult<OrderDto>> Create([FromBody] CreateOrderRequest request)
    {
        var userId = User.GetUserId();

        var cartItems = await _db.CartItems
            .Include(i => i.Product)
            .Where(i => i.UserId == userId)
            .ToListAsync();

        if (cartItems.Count == 0)
            return BadRequest(new { message = "سبد خرید شما خالی است." });

        await using var transaction = await _db.Database.BeginTransactionAsync();

        var order = new Order
        {
            OrderNumber = await GenerateOrderNumberAsync(),
            UserId = userId,
            Status = OrderStatus.Pending,
            ShippingFullName = request.FullName.Trim(),
            ShippingPhone = request.Phone.Trim(),
            ShippingCity = request.City.Trim(),
            ShippingAddress = request.Address.Trim(),
            ShippingPostalCode = request.PostalCode?.Trim(),
            Note = request.Note?.Trim(),
            CreatedAt = DateTime.UtcNow
        };

        foreach (var item in cartItems)
        {
            var product = item.Product;
            if (product is null || !product.IsActive)
                return BadRequest(new { message = "یکی از محصولات سبد خرید دیگر در دسترس نیست." });

            if (product.Stock < item.Quantity)
                return BadRequest(new { message = $"موجودی «{product.Name}» کافی نیست. موجودی فعلی: {product.Stock}" });

            var unitPrice = product.FinalPrice;

            order.Items.Add(new OrderItem
            {
                ProductId = product.Id,
                ProductName = product.Name,
                ProductSlug = product.Slug,
                ImageUrl = product.ImageUrl,
                UnitPrice = unitPrice,
                Quantity = item.Quantity
            });

            order.DiscountAmount += (product.Price - unitPrice) * item.Quantity;
            product.Stock -= item.Quantity;
        }

        order.TotalAmount = order.Items.Sum(i => i.UnitPrice * i.Quantity);

        _db.Orders.Add(order);
        _db.CartItems.RemoveRange(cartItems);

        await _db.SaveChangesAsync();
        await transaction.CommitAsync();

        return Ok(order.ToDto());
    }

    [HttpGet]
    public async Task<ActionResult<PagedResult<OrderDto>>> MyOrders([FromQuery] int page = 1, [FromQuery] int pageSize = 10)
    {
        var userId = User.GetUserId();
        page = page < 1 ? 1 : page;
        pageSize = pageSize is < 1 or > 50 ? 10 : pageSize;

        var query = _db.Orders.AsNoTracking()
            .Include(o => o.Items)
            .Where(o => o.UserId == userId);

        var total = await query.CountAsync();
        var orders = await query
            .OrderByDescending(o => o.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return Ok(PagedResult<OrderDto>.Create(
            orders.Select(o => o.ToDto()).ToList(), total, page, pageSize));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<OrderDto>> GetById(int id)
    {
        var userId = User.GetUserId();
        var isAdmin = User.IsInRole(Roles.Admin);

        var order = await _db.Orders.AsNoTracking()
            .Include(o => o.Items)
            .Include(o => o.User)
            .FirstOrDefaultAsync(o => o.Id == id && (isAdmin || o.UserId == userId));

        if (order is null)
            return NotFound(new { message = "سفارش یافت نشد." });

        return Ok(order.ToDto());
    }

    private async Task<string> GenerateOrderNumberAsync()
    {
        for (var attempt = 0; attempt < 10; attempt++)
        {
            var candidate = $"AR-{DateTime.UtcNow:yyMMdd}-{Random.Shared.Next(1000, 9999)}";
            if (!await _db.Orders.AnyAsync(o => o.OrderNumber == candidate))
                return candidate;
        }

        return $"AR-{DateTime.UtcNow:yyMMddHHmmss}";
    }
}
