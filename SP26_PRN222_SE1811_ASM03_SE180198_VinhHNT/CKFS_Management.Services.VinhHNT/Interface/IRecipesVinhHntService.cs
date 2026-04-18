using CKFS_Management.Entities.VinhHNT.Models;

namespace CKFS_Management.Services.VinhHNT.Interface;

public interface IRecipesVinhHntService
{
    Task<List<RecipeVinhHnt>> GetAllAsync();
    Task<RecipeVinhHnt?> GetByIdAsync(int? id);
    Task<List<RecipeVinhHnt>> SearchAsync(string? productName, string? ingredientName, string? unit);
    Task<int> CreateAsync(RecipeVinhHnt recipe);
    Task<int> UpdateAsync(RecipeVinhHnt recipe);
    Task<bool> DeleteAsync(int? id);
}
