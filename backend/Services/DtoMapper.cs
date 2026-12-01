using Shop.Api.Dtos;
using Shop.Api.Models;

namespace Shop.Api.Services;

public static class DtoMapper
{
    public static ProductListDto ToListDto(this Product product) => new()
    {
        Id = product.Id,
        Name = product.Name,
        Slug = product.Slug,
        ShortDescription = product.ShortDescription,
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

    public static CategoryDto ToDto(this Category category, int productCount = 0) => new()
    {
        Id = category.Id,
        Name = category.Name,
        Slug = category.Slug,
        Description = category.Description,
        ImageUrl = category.ImageUrl,
        IsActive = category.IsActive,
        DisplayOrder = category.DisplayOrder,
        ProductCount = productCount
    };

    public static OrderDto ToDto(this Order order) => new()
    {
        Id = order.Id,
        OrderNumber = order.OrderNumber,
        Status = order.Status,
        TotalAmount = order.TotalAmount,
        DiscountAmount = order.DiscountAmount,
        CreatedAt = order.CreatedAt,
        ShippingFullName = order.ShippingFullName,
        ShippingPhone = order.ShippingPhone,
        ShippingCity = order.ShippingCity,
        ShippingAddress = order.ShippingAddress,
        ShippingPostalCode = order.ShippingPostalCode,
        Note = order.Note,
        ItemCount = order.Items.Sum(i => i.Quantity),
        CustomerName = order.User?.FullName,
        CustomerEmail = order.User?.Email,
        Items = order.Items.Select(i => new OrderItemDto
        {
            Id = i.Id,
            ProductId = i.ProductId,
            ProductName = i.ProductName,
            ProductSlug = i.ProductSlug,
            ImageUrl = i.ImageUrl,
            UnitPrice = i.UnitPrice,
            Quantity = i.Quantity,
            LineTotal = i.LineTotal
        }).ToList()
    };

    public static CartItemDto ToDto(this CartItem item)
    {
        var product = item.Product!;
        return new CartItemDto
        {
            Id = item.Id,
            ProductId = item.ProductId,
            Name = product.Name,
            Slug = product.Slug,
            ImageUrl = product.ImageUrl,
            UnitPrice = product.FinalPrice,
            OriginalPrice = product.Price,
            Quantity = item.Quantity,
            Stock = product.Stock
        };
    }
}
