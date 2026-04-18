using System.ComponentModel.DataAnnotations;

namespace CKFS_Management.Entities.VinhHNT.Models;

public partial class ProductTaiLd
{
    public int ProductId { get; set; }
    [Required(ErrorMessage = "Product Name is required")]
    public string? Code { get; set; }

    public string? Name { get; set; }
    [Required(ErrorMessage = "Name Name is required")]
    public int? CategoryId { get; set; }

    public string? ProductType { get; set; }

    public string? BaseUnit { get; set; }

    public decimal? StandardCost { get; set; }

    public string? Status { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual ICollection<RecipeVinhHnt> RecipeVinhHntProducts { get; set; } = new List<RecipeVinhHnt>();

    public virtual ICollection<RecipeVinhHnt> RecipeVinhHntIngredients { get; set; } = new List<RecipeVinhHnt>();
}
