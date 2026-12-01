namespace Shop.Api.Models;

public class Product
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string? ShortDescription { get; set; }
    public string? Description { get; set; }
    public decimal Price { get; set; }
    public decimal? DiscountPrice { get; set; }
    public int Stock { get; set; }
    public string? ImageUrl { get; set; }
    public bool IsActive { get; set; } = true;
    public bool IsFeatured { get; set; }
    public int CategoryId { get; set; }
    public Category? Category { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public decimal FinalPrice => DiscountPrice.HasValue && DiscountPrice.Value < Price ? DiscountPrice.Value : Price;
    public int DiscountPercent => Price <= 0 || !DiscountPrice.HasValue || DiscountPrice.Value >= Price
        ? 0
        : (int)Math.Round((Price - DiscountPrice.Value) / Price * 100);
}
