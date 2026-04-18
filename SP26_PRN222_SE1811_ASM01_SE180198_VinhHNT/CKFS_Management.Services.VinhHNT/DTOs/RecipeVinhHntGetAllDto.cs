namespace CKFS_Management.Services.VinhHNT.DTOs;

public class RecipeVinhHntGetAllDto
{
    public int RecipeId { get; set; }

    public int? ProductId { get; set; }

    public int? IngredientId { get; set; }

    public decimal? Quantity { get; set; }

    public string? Unit { get; set; }

    public int? Version { get; set; }

    public DateTime? CreatedAt { get; set; }

    public string? ProductName { get; set; }

    public string? IngredientName { get; set; }
}
