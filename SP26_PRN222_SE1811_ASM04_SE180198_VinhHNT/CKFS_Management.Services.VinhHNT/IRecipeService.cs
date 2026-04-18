using CKFS_Management.Entities.VinhHNT;

namespace CKFS_Management.Services.VinhHNT;

public interface IRecipeService
{
    Task<PagedResult<RecipeVinhHnt>> GetPagedAsync(string? search, string? product, string? unit, decimal? quantity, int page, int pageSize);
    Task<List<RecipeVinhHnt>> GetAllAsync();
    Task<RecipeVinhHnt?> GetByIdAsync(int? id);
    Task<int> CreateAsync(RecipeVinhHnt recipe);
    Task<int> UpdateAsync(RecipeVinhHnt recipe);
    Task<bool> DeleteAsync(int? id);
}
