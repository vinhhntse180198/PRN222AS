using CKFS_Management.Entities.VinhHNT;
using CKFS_Management.Repositories.VinhHNT;

namespace CKFS_Management.Services.VinhHNT;

public class RecipeService : IRecipeService
{
    private readonly RecipeRepository _repo;

    public RecipeService(RecipeRepository repo)
    {
        _repo = repo;
    }

    public async Task<PagedResult<RecipeVinhHnt>> GetPagedAsync(string? search, string? product, string? unit, decimal? quantity, int page, int pageSize)
    {
        if (page < 1) page = 1;
        if (pageSize <= 0) pageSize = 9999;
        if (pageSize > 9999) pageSize = 9999;
        var (items, totalCount) = await _repo.GetPagedAsync(search, product, unit, quantity, page, pageSize);
        return new PagedResult<RecipeVinhHnt>
        {
            Items = items,
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize
        };
    }

    public async Task<List<RecipeVinhHnt>> GetAllAsync()
    {
        return await _repo.GetAllWithDetailsAsync();
    }

    public async Task<RecipeVinhHnt?> GetByIdAsync(int? id)
    {
        return await _repo.GetByIdWithDetailsAsync(id);
    }

    public async Task<int> CreateAsync(RecipeVinhHnt recipe)
    {
        return await _repo.CreateAsync(recipe);
    }

    public async Task<int> UpdateAsync(RecipeVinhHnt recipe)
    {
        return await _repo.UpdateAsync(recipe);
    }

    public async Task<bool> DeleteAsync(int? id)
    {
        var item = await _repo.GetByIdAsync(id);
        if (item == null) return false;
        return await _repo.RemoveAsync(item);
    }
}
