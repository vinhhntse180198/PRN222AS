using System.ComponentModel.DataAnnotations;

namespace CKFS_Management.Services.VinhHNT.DTOs;

public class RecipeVinhHntCreatedDto
{
    public int? ProductId { get; set; }

    public int? IngredientId { get; set; }

    [Required]
    public decimal? Quantity { get; set; }

    public string? Unit { get; set; }

    public int? Version { get; set; } = 1;

    public DateTime? CreatedAt { get; set; } = DateTime.Now;
}
