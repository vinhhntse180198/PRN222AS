using CKFS_Management.Entities.VinhHNT.Models;
using CKFS_Management.Repositories.VinhHNT.Base;
using CKFS_Management.Repositories.VinhHNT.DBContext;
using CKFS_Management.Repositories.VinhHNT.Models;
using Microsoft.EntityFrameworkCore;

namespace CKFS_Management.Repositories.VinhHNT;

public class RecipesVinhHntRepository : GenericRepository<RecipeVinhHnt>
{
    public RecipesVinhHntRepository() { }

    public RecipesVinhHntRepository(CKFSDbContext context) => _context = context;

    public new async Task<List<RecipeVinhHnt>> GetAllAsync()
    {
        return await _context.RecipesVinhHnt
            .Include(r => r.Product)
            .Include(r => r.Ingredient)
            .ToListAsync();
    }

    public new async Task<RecipeVinhHnt?> GetByIdAsync(int id)
    {
        return await _context.RecipesVinhHnt
            .Include(r => r.Product)
            .Include(r => r.Ingredient)
            .FirstOrDefaultAsync(r => r.RecipeId == id);
    }

    public async Task<List<RecipeVinhHnt>> SearchAsync(RecipeVinhHntSearchOptions options)
    {
        var unit = options.Unit ?? string.Empty;
        var quantity = options.Quantity;
        var productId = options.ProductId;
        var ingredientId = options.IngredientId;

        var query = _context.RecipesVinhHnt
            .Include(r => r.Product)
            .Include(r => r.Ingredient)
            .AsQueryable();

        if (!string.IsNullOrEmpty(unit))
            query = query.Where(r => r.Unit != null && r.Unit.Contains(unit));

        if (quantity.HasValue && quantity.Value > 0)
            query = query.Where(r => r.Quantity == quantity);

        if (productId.HasValue && productId.Value > 0)
            query = query.Where(r => r.ProductId == productId);

        if (ingredientId.HasValue && ingredientId.Value > 0)
            query = query.Where(r => r.IngredientId == ingredientId);

        return await query.ToListAsync();
    }
}
