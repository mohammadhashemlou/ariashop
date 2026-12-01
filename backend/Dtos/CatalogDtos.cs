using System.ComponentModel.DataAnnotations;

namespace Shop.Api.Dtos;

public class ProductListDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string? ShortDescription { get; set; }
    public decimal Price { get; set; }
    public decimal? DiscountPrice { get; set; }
    public decimal FinalPrice { get; set; }
    public int DiscountPercent { get; set; }
    public int Stock { get; set; }
    public string? ImageUrl { get; set; }
    public bool IsActive { get; set; }
    public bool IsFeatured { get; set; }
    public int CategoryId { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public string CategorySlug { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}

public class ProductDetailDto : ProductListDto
{
    public string? Description { get; set; }
    public List<ProductListDto> Related { get; set; } = new();
}

public class ProductQuery
{
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 12;
    public string? Search { get; set; }
    public string? Category { get; set; }
    public string? Sort { get; set; }
    public decimal? MinPrice { get; set; }
    public decimal? MaxPrice { get; set; }
    public bool? InStock { get; set; }
}

public class ProductUpsertRequest
{
    [Required(ErrorMessage = "نام محصول الزامی است.")]
    [MaxLength(200)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(220)]
    public string? Slug { get; set; }

    [MaxLength(400)]
    public string? ShortDescription { get; set; }

    [MaxLength(4000)]
    public string? Description { get; set; }

    [Range(0, double.MaxValue, ErrorMessage = "قیمت نمی‌تواند منفی باشد.")]
    public decimal Price { get; set; }

    [Range(0, double.MaxValue, ErrorMessage = "قیمت با تخفیف نمی‌تواند منفی باشد.")]
    public decimal? DiscountPrice { get; set; }

    [Range(0, int.MaxValue, ErrorMessage = "موجودی نمی‌تواند منفی باشد.")]
    public int Stock { get; set; }

    [MaxLength(400)]
    public string? ImageUrl { get; set; }

    public bool IsActive { get; set; } = true;
    public bool IsFeatured { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "دسته‌بندی را انتخاب کنید.")]
    public int CategoryId { get; set; }
}

public class CategoryDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? ImageUrl { get; set; }
    public bool IsActive { get; set; }
    public int DisplayOrder { get; set; }
    public int ProductCount { get; set; }
}

public class CategoryUpsertRequest
{
    [Required(ErrorMessage = "نام دسته‌بندی الزامی است.")]
    [MaxLength(120)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(140)]
    public string? Slug { get; set; }

    [MaxLength(500)]
    public string? Description { get; set; }

    [MaxLength(400)]
    public string? ImageUrl { get; set; }

    public bool IsActive { get; set; } = true;
    public int DisplayOrder { get; set; }
}
