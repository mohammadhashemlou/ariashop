using System.ComponentModel.DataAnnotations;

namespace Shop.Api.Dtos;

public class CartItemDto
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string? ImageUrl { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal OriginalPrice { get; set; }
    public int Quantity { get; set; }
    public int Stock { get; set; }
    public decimal LineTotal => UnitPrice * Quantity;
}

public class CartDto
{
    public List<CartItemDto> Items { get; set; } = new();
    public int ItemCount => Items.Sum(i => i.Quantity);
    public decimal Subtotal => Items.Sum(i => i.UnitPrice * i.Quantity);
    public decimal OriginalTotal => Items.Sum(i => i.OriginalPrice * i.Quantity);
    public decimal Discount => OriginalTotal - Subtotal;
    public decimal Total => Subtotal;
}

public class AddToCartRequest
{
    [Range(1, int.MaxValue, ErrorMessage = "شناسه محصول نامعتبر است.")]
    public int ProductId { get; set; }

    [Range(1, 99, ErrorMessage = "تعداد باید بین ۱ تا ۹۹ باشد.")]
    public int Quantity { get; set; } = 1;
}

public class UpdateCartItemRequest
{
    [Range(0, 99, ErrorMessage = "تعداد باید بین ۰ تا ۹۹ باشد.")]
    public int Quantity { get; set; }
}

public class MergeCartRequest
{
    public List<AddToCartRequest> Items { get; set; } = new();
}
