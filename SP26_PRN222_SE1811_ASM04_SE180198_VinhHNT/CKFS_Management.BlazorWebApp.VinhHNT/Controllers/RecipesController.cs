using CKFS_Management.Entities.VinhHNT;
using CKFS_Management.Services.VinhHNT;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CKFS_Management.BlazorWebApp.VinhHNT.Controllers;

[Authorize]
public class RecipesController : Controller
{
    private const string RolesAdminStaff = "Admin,Administrator,Staff";
    private const string RoleAdmin = "Admin,Administrator";
    private readonly IRecipeService _recipeService;
    private readonly IProductService _productService;

    public RecipesController(IRecipeService recipeService, IProductService productService)
    {
        _recipeService = recipeService;
        _productService = productService;
    }

    public async Task<IActionResult> Index(string? search, string? product, string? unit, decimal? quantity, int page = 1, int pageSize = 5, CancellationToken cancellationToken = default)
    {
        if (page < 1) page = 1;
        if (pageSize <= 0) pageSize = 9999;
        if (pageSize > 9999) pageSize = 9999;
        var paged = await _recipeService.GetPagedAsync(search, product, unit, quantity, page, pageSize);
        ViewBag.Search = search;
        ViewBag.Product = product;
        ViewBag.Unit = unit;
        ViewBag.Quantity = quantity;
        ViewBag.PageSize = pageSize;
        ViewBag.CanCreate = User.IsInRole("Admin") || User.IsInRole("Administrator") || User.IsInRole("Staff");
        ViewBag.CanDelete = User.IsInRole("Admin") || User.IsInRole("Administrator");
        return View(paged);
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();
        var recipe = await _recipeService.GetByIdAsync(id);
        if (recipe == null) return NotFound();
        return View(recipe);
    }

    [HttpGet]
    [Authorize(Roles = RolesAdminStaff)]
    public async Task<IActionResult> Create()
    {
        ViewBag.Products = await _productService.GetActiveProductsAsync();
        return View(new RecipeVinhHnt());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = RolesAdminStaff)]
    public async Task<IActionResult> Create(RecipeVinhHnt recipe)
    {
        recipe.CreatedAt = DateTime.Now;
        if (recipe.Version == null) recipe.Version = 1;
        await _recipeService.CreateAsync(recipe);
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    [Authorize(Roles = RolesAdminStaff)]
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();
        var recipe = await _recipeService.GetByIdAsync(id);
        if (recipe == null) return NotFound();
        ViewBag.Products = await _productService.GetActiveProductsAsync();
        return View(recipe);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = RolesAdminStaff)]
    public async Task<IActionResult> Edit(int id, RecipeVinhHnt recipe)
    {
        if (id != recipe.RecipeID) return NotFound();
        await _recipeService.UpdateAsync(recipe);
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    [Authorize(Roles = RoleAdmin)]
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();
        var recipe = await _recipeService.GetByIdAsync(id);
        if (recipe == null) return NotFound();
        return View(recipe);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    [Authorize(Roles = RoleAdmin)]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        await _recipeService.DeleteAsync(id);
        return RedirectToAction(nameof(Index));
    }
}
