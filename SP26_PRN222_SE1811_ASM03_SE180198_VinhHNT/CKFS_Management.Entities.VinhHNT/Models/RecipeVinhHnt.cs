#nullable disable
using System.ComponentModel.DataAnnotations.Schema;

namespace CKFS_Management.Entities.VinhHNT.Models;

[Table("recipes_VinhHNT")]
public class RecipeVinhHnt
{
    [Column("RecipeID")]
    public int RecipeId { get; set; }
    [Column("ProductID")]
    public int? ProductId { get; set; }
    [Column("IngredientID")]
    public int? IngredientId { get; set; }
    [Column("quantity")]
    public decimal? Quantity { get; set; }
    [Column("unit")]
    public string Unit { get; set; }
    [Column("version")]
    public int? Version { get; set; }
    [Column("created_at")]
    public DateTime? CreatedAt { get; set; }

    public virtual ProductTaiLd Product { get; set; }
    public virtual ProductTaiLd Ingredient { get; set; }
}
