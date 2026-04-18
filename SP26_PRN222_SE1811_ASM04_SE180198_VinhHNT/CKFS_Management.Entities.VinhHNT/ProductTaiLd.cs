using System.ComponentModel.DataAnnotations;

namespace CKFS_Management.Entities.VinhHNT;

public class ProductTaiLd
{
    public int ProductID { get; set; }
    [Required(ErrorMessage = "Product Name is required")]
    public string? Code { get; set; }
    [Required(ErrorMessage = "Code Name is required")]
    public string? Name { get; set; }
    [Required(ErrorMessage = "Name Name is required")]
    public int? CategoryID { get; set; }
    [Required(ErrorMessage = "Category Name is required")]
    public string? ProductType { get; set; }
    [Required(ErrorMessage = "ProductType Name is required")]
    public string? BaseUnit { get; set; }
    [Required(ErrorMessage = "BaseUnit Name is required")]
    public decimal? StandardCost { get; set; }
    [Required(ErrorMessage = "StandardCost Name is required")]
    public string? Status { get; set; }
    [Required(ErrorMessage = "Status Name is required")]
    public DateTime? CreatedAt { get; set; }
    [Required(ErrorMessage = "CreatedAt Name is required")]

    public virtual ProductCategory? Category { get; set; }
    [Required(ErrorMessage = "ProductCategory Name is required")]
    public virtual ICollection<RecipeVinhHnt> RecipesAsProduct { get; set; } = new List<RecipeVinhHnt>();
    public virtual ICollection<RecipeVinhHnt> RecipesAsIngredient { get; set; } = new List<RecipeVinhHnt>();
}
