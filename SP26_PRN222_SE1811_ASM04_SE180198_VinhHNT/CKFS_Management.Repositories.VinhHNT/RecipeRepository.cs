using CKFS_Management.Entities.VinhHNT;
using CKFS_Management.Repositories.VinhHNT.Base;
using Microsoft.EntityFrameworkCore;

namespace CKFS_Management.Repositories.VinhHNT;

public class RecipeRepository : GenericRepository<RecipeVinhHnt>
{
    public RecipeRepository(CKFSDbContext context) : base(context) { }

    public async Task<List<RecipeVinhHnt>> GetAllWithDetailsAsync()
    {
        return await Context.RecipesVinhHnt
            .Include(r => r.Product)
            .Include(r => r.Ingredient)
            .OrderBy(r => r.RecipeID)
            .ToListAsync();
    }

    public async Task<RecipeVinhHnt?> GetByIdWithDetailsAsync(int? id)
    {
        return await Context.RecipesVinhHnt
            .Include(r => r.Product)
            .Include(r => r.Ingredient)
            .FirstOrDefaultAsync(r => r.RecipeID == id);
    }

    public async Task<(List<RecipeVinhHnt> Items, int TotalCount)> GetPagedAsync(string? search, string? product, string? unit, decimal? quantity, int page, int pageSize)
    {
        var query = Context.RecipesVinhHnt
            .Include(r => r.Product)
            .Include(r => r.Ingredient)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLower();
            query = query.Where(r =>
                (r.Product != null && (r.Product.Name != null && r.Product.Name.ToLower().Contains(term) || r.Product.Code != null && r.Product.Code.ToLower().Contains(term))) ||
                (r.Ingredient != null && (r.Ingredient.Name != null && r.Ingredient.Name.ToLower().Contains(term) || r.Ingredient.Code != null && r.Ingredient.Code.ToLower().Contains(term))) ||
                (r.Unit != null && r.Unit.ToLower().Contains(term)));
        }
        if (!string.IsNullOrWhiteSpace(product))
        {
            var p = product.Trim().ToLower();
            query = query.Where(r =>
                (r.Product != null && (r.Product.Name != null && r.Product.Name.ToLower().Contains(p) || r.Product.Code != null && r.Product.Code.ToLower().Contains(p))) ||
                (r.Ingredient != null && (r.Ingredient.Name != null && r.Ingredient.Name.ToLower().Contains(p) || r.Ingredient.Code != null && r.Ingredient.Code.ToLower().Contains(p))));
        }
        if (!string.IsNullOrWhiteSpace(unit))
            query = query.Where(r => r.Unit != null && r.Unit.ToLower().Contains(unit.Trim().ToLower()));
        if (quantity.HasValue && quantity.Value >= 0)
            query = query.Where(r => r.Quantity.HasValue && r.Quantity.Value == quantity.Value);

        var totalCount = await query.CountAsync();
        var items = await query
            .OrderBy(r => r.RecipeID)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return (items, totalCount);
    }
}
