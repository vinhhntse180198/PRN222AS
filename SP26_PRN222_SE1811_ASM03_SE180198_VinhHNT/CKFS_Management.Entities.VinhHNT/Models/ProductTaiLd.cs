#nullable disable
using System.ComponentModel.DataAnnotations.Schema;

namespace CKFS_Management.Entities.VinhHNT.Models;

[Table("products_TaiLD")]
public class ProductTaiLd
{
    [Column("ProductID")]
    public int ProductId { get; set; }
    [Column("code")]
    public string Code { get; set; }
    [Column("name")]
    public string Name { get; set; }
    [Column("CategoryID")]
    public int? CategoryId { get; set; }
    [Column("product_type")]
    public string ProductType { get; set; }
    [Column("base_unit")]
    public string BaseUnit { get; set; }
    [Column("standard_cost")]
    public decimal? StandardCost { get; set; }
    [Column("status")]
    public string Status { get; set; }
    [Column("created_at")]
    public DateTime? CreatedAt { get; set; }

    public virtual ProductCategory Category { get; set; }
    public virtual ICollection<RecipeVinhHnt> RecipesAsProduct { get; set; } = new List<RecipeVinhHnt>();
    public virtual ICollection<RecipeVinhHnt> RecipesAsIngredient { get; set; } = new List<RecipeVinhHnt>();
}
