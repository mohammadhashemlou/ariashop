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
[Route("api/admin/stats")]
public class AdminStatsController : ControllerBase
{
    private readonly AppDbContext _db;

    public AdminStatsController(AppDbContext db) => _db = db;

    [HttpGet]
    public async Task<ActionResult<DashboardStatsDto>> Get()
    {
        var paidStatuses = new[] { OrderStatus.Paid, OrderStatus.Shipped, OrderStatus.Delivered };

        var stats = new DashboardStatsDto
        {
            TotalOrders = await _db.Orders.CountAsync(),
            PendingOrders = await _db.Orders.CountAsync(o => o.Status == OrderStatus.Pending),
            TotalProducts = await _db.Products.CountAsync(),
            TotalCustomers = await _db.Users.CountAsync(u => u.Role == Roles.Customer),
            LowStockProducts = await _db.Products.CountAsync(p => p.Stock > 0 && p.Stock <= 5),
            OutOfStockProducts = await _db.Products.CountAsync(p => p.Stock == 0),
            TotalRevenue = await _db.Orders
                .Where(o => paidStatuses.Contains(o.Status))
                .SumAsync(o => (decimal?)o.TotalAmount) ?? 0m
        };

        var since = DateTime.UtcNow.Date.AddDays(-6);

        var recentOrders = await _db.Orders.AsNoTracking()
            .Include(o => o.Items)
            .Include(o => o.User)
            .Where(o => o.CreatedAt >= since)
            .ToListAsync();

        stats.SalesLast7Days = Enumerable.Range(0, 7)
            .Select(offset =>
            {
                var day = since.AddDays(offset);
                var dayOrders = recentOrders.Where(o => o.CreatedAt.Date == day && o.Status != OrderStatus.Canceled).ToList();

                return new SalesPointDto
                {
                    Date = day.ToString("yyyy-MM-dd"),
                    Amount = dayOrders.Sum(o => o.TotalAmount),
                    Orders = dayOrders.Count
                };
            })
            .ToList();

        stats.TopProducts = await _db.OrderItems.AsNoTracking()
            .Where(i => i.Order!.Status != OrderStatus.Canceled)
            .GroupBy(i => i.ProductName)
            .Select(g => new TopProductDto
            {
                Name = g.Key,
                Quantity = g.Sum(x => x.Quantity),
                Revenue = g.Sum(x => x.UnitPrice * x.Quantity)
            })
            .OrderByDescending(x => x.Quantity)
            .Take(5)
            .ToListAsync();

        var latest = await _db.Orders.AsNoTracking()
            .Include(o => o.Items)
            .Include(o => o.User)
            .OrderByDescending(o => o.CreatedAt)
            .Take(5)
            .ToListAsync();

        stats.RecentOrders = latest.Select(o => o.ToDto()).ToList();

        return Ok(stats);
    }
}
