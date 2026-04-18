using System.ComponentModel.DataAnnotations;

namespace CKFS_Management.Entities.VinhHNT;

public class RecipeVinhHnt
{
    public int RecipeID { get; set; }
    [Required(ErrorMessage = "Recipe Name is required")]
    public int? ProductID { get; set; }
    [Required(ErrorMessage = "Product Name is required")]
    public int? IngredientID { get; set; }
    [Required(ErrorMessage = "Ingredient Name is required")]
    public decimal? Quantity { get; set; }
    [Required(ErrorMessage = "Quantity Name is required")]
    public string? Unit { get; set; }
    [Required(ErrorMessage = "Unit Name is required")]
    public int? Version { get; set; }
    [Required(ErrorMessage = "Version Name is required")]
    public DateTime? CreatedAt { get; set; }
    [Required(ErrorMessage = "CreatedAt Name is required")]

    public virtual ProductTaiLd? Product { get; set; }
    public virtual ProductTaiLd? Ingredient { get; set; }
}
