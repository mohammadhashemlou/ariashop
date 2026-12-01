using System.ComponentModel.DataAnnotations;
using Shop.Api.Models;

namespace Shop.Api.Dtos;

public class CreateOrderRequest
{
    [Required(ErrorMessage = "نام گیرنده الزامی است.")]
    [MaxLength(120)]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "شماره تماس الزامی است.")]
    [RegularExpression(@"^0\d{10}$", ErrorMessage = "شماره موبایل باید ۱۱ رقم و با صفر شروع شود.")]
    public string Phone { get; set; } = string.Empty;

    [Required(ErrorMessage = "شهر الزامی است.")]
    [MaxLength(80)]
    public string City { get; set; } = string.Empty;

    [Required(ErrorMessage = "نشانی الزامی است.")]
    [MinLength(10, ErrorMessage = "نشانی باید حداقل ۱۰ کاراکتر باشد.")]
    [MaxLength(600)]
    public string Address { get; set; } = string.Empty;

    [MaxLength(20)]
    public string? PostalCode { get; set; }

    [MaxLength(600)]
    public string? Note { get; set; }
}

public class OrderItemDto
{
    public int Id { get; set; }
    public int? ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string? ProductSlug { get; set; }
    public string? ImageUrl { get; set; }
    public decimal UnitPrice { get; set; }
    public int Quantity { get; set; }
    public decimal LineTotal { get; set; }
}

public class OrderDto
{
    public int Id { get; set; }
    public string OrderNumber { get; set; } = string.Empty;
    public OrderStatus Status { get; set; }
    public decimal TotalAmount { get; set; }
    public decimal DiscountAmount { get; set; }
    public DateTime CreatedAt { get; set; }
    public string ShippingFullName { get; set; } = string.Empty;
    public string ShippingPhone { get; set; } = string.Empty;
    public string ShippingCity { get; set; } = string.Empty;
    public string ShippingAddress { get; set; } = string.Empty;
    public string? ShippingPostalCode { get; set; }
    public string? Note { get; set; }
    public int ItemCount { get; set; }
    public List<OrderItemDto> Items { get; set; } = new();
    public string? CustomerName { get; set; }
    public string? CustomerEmail { get; set; }
}

public class UpdateOrderStatusRequest
{
    [Required]
    public OrderStatus Status { get; set; }
}

public class OrderQuery
{
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;
    public string? Status { get; set; }
    public string? Search { get; set; }
}
