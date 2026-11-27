using ShopApp.Core.Models;

public class Product
{
    public int ProductId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public decimal Price { get; set; }
    public decimal? DiscountedPrice { get; set; } 
    public string? Weight { get; set; }
    public string? Guarantee { get; set; }
    public int CategoryId { get; set; }
    public int? SupplierId { get; set; } 
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public string? CategoryName { get; set; }
    public string? SupplierName { get; set; }

    public ProductCategory? Category { get; set; }
    public Supplier? Supplier { get; set; }
}