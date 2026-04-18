using CKFS_Management.Entities.VinhHNT.Models;
using CKFS_Management.Repositories.VinhHNT.Base;
using CKFS_Management.Repositories.VinhHNT.DBContext;
using Microsoft.EntityFrameworkCore;

namespace CKFS_Management.Repositories.VinhHNT;

public class RecipesVinhHntRepositories : GenericRepository<RecipeVinhHnt>
{
    public RecipesVinhHntRepositories()
    {
    }

    public RecipesVinhHntRepositories(CKFS_ManagementContext context) => _context = context;

    public new async Task<List<RecipeVinhHnt>> GetAllAsync()
    {
        var items = await _context.RecipesVinhHnt
            .Include(r => r.Product)
            .Include(r => r.Ingredient)
            .ToListAsync();
        return items ?? new List<RecipeVinhHnt>();
    }

    public new async Task<RecipeVinhHnt?> GetById(int recipeId)
    {
        var item = await _context.RecipesVinhHnt
            .Include(r => r.Product)
            .Include(r => r.Ingredient)
            .FirstOrDefaultAsync(c => c.RecipeId == recipeId);
        return item;
    }

    public new async Task<RecipeVinhHnt?> GetByIdAsync(int? id)
    {
        if (id == null) return null;
        var item = await _context.RecipesVinhHnt
            .Include(r => r.Product)
            .Include(r => r.Ingredient)
            .FirstOrDefaultAsync(c => c.RecipeId == id);
        return item;
    }

    public async Task<List<RecipeVinhHnt>> SearchAsync(string? productName, string? ingredientName, string? unit)
    {
        return await _context.RecipesVinhHnt
            .Include(r => r.Product)
            .Include(r => r.Ingredient)
            .Where(c =>
                (string.IsNullOrEmpty(productName) || (c.Product != null && c.Product.Name != null && c.Product.Name.Contains(productName))) &&
                (string.IsNullOrEmpty(ingredientName) || (c.Ingredient != null && c.Ingredient.Name != null && c.Ingredient.Name.Contains(ingredientName))) &&
                (string.IsNullOrEmpty(unit) || (c.Unit != null && c.Unit.Contains(unit)))
            )
            .OrderByDescending(c => c.CreatedAt)
            .ToListAsync();
    }
}
