using System.ComponentModel.DataAnnotations;

namespace EcommerceApp.Domain.Entities;

public class Category : BaseEntity
{
    [Required, StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [StringLength(500)]
    public string? Description { get; set; }

    public ICollection<Product> Products { get; set; } = new List<Product>();
}

