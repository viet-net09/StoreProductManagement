using System.ComponentModel.DataAnnotations;

namespace StoreProductManagement.Models;

public partial class Category
{
    public Category()
    {
        Products = new HashSet<Product>();
    }

    public int Id { get; set; }

    [Required(ErrorMessage = "Category name is required.")]
    [StringLength(100)]
    public string Name { get; set; } = null!;

    public byte? Status { get; set; }
    public DateTime? CreatedDate { get; set; }

    [StringLength(100)]
    public string? Image { get; set; }

    [StringLength(350)]
    public string? Description { get; set; }

    public virtual ICollection<Product> Products { get; set; }
}
