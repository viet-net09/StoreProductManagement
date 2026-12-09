using System.ComponentModel.DataAnnotations;

namespace StoreProductManagement.Models;

public partial class Product
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Product name is required.")]
    [StringLength(100)]
    public string Name { get; set; } = null!;

    [Range(0, double.MaxValue, ErrorMessage = "Price must be non-negative.")]
    public double Price { get; set; }

    [Range(0, double.MaxValue, ErrorMessage = "Sale price must be non-negative.")]
    public double? SalePrice { get; set; }

    public byte? Status { get; set; }

    [Display(Name = "Category")]
    public int CategoryId { get; set; }

    [DataType(DataType.Date)]
    public DateTime? CreatedDate { get; set; }

    [StringLength(100)]
    public string? Image { get; set; }

    [StringLength(350)]
    public string? Description { get; set; }

    public virtual Category? Category { get; set; }
}
