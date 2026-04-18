using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using CKFS_Management.Entities.VinhHNT.Models;
using CKFS_Management.MVCWebApp.VinhHNT.ViewModels;
using CKFS_Management.Repositories.VinhHNT.Models;
using CKFS_Management.Services.VinhHNT;
using CKFS_Management.Services.VinhHNT.DTOs;

namespace CKFS_Management.MVCWebApp.VinhHNT.Controllers;

[Authorize]
public class RecipesVinhHntsController : Controller
{
    private readonly IRecipeVinhHntService _recipeService;
    private readonly ProductTaiLdService _productService;

    public RecipesVinhHntsController(IRecipeVinhHntService recipeService, ProductTaiLdService productService)
    {
        _recipeService = recipeService;
        _productService = productService;
    }

    public async Task<IActionResult> Index(RecipeVinhHntSearchOptions option, PagedRequest pagedRequest)
    {
        var list = await _recipeService.SearchAsync(option);
        var paged = await _recipeService.PaginateAsync(list, pagedRequest);

        var vm = new RecipeVinhHntPageViewModel
        {
            PagedResult = paged,
            Option = option,
            PagedRequest = pagedRequest
        };

        return View(vm);
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();

        var entity = await _recipeService.GetByIdAsync(id.Value);
        if (entity == null) return NotFound();

        return View(entity);
    }

    public async Task<IActionResult> Create()
    {
        var products = await _productService.GetAllAsync();
        ViewData["ProductId"] = new SelectList(products, "ProductId", "Name");
        ViewData["IngredientId"] = new SelectList(products, "ProductId", "Name");
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("ProductId,IngredientId,Quantity,Unit,Version,CreatedAt")] RecipeVinhHntCreatedDto request)
    {
        if (ModelState.IsValid)
        {
            var result = await _recipeService.CreateAsync(request);
            if (result > 0)
                return RedirectToAction(nameof(Index));
        }

        var products = await _productService.GetAllAsync();
        ViewData["ProductId"] = new SelectList(products, "ProductId", "Name", request.ProductId);
        ViewData["IngredientId"] = new SelectList(products, "ProductId", "Name", request.IngredientId);
        return View(request);
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();

        var entity = await _recipeService.GetByIdAsync(id.Value);
        if (entity == null) return NotFound();

        var products = await _productService.GetAllAsync();
        ViewData["ProductId"] = new SelectList(products, "ProductId", "Name", entity.ProductId);
        ViewData["IngredientId"] = new SelectList(products, "ProductId", "Name", entity.IngredientId);
        return View(entity);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(RecipeVinhHnt recipeVinhHnt)
    {
        if (ModelState.IsValid)
        {
            try
            {
                var result = await _recipeService.UpdateAsync(recipeVinhHnt);
                if (result > 0)
                    return RedirectToAction(nameof(Index));
            }
            catch
            {
                throw;
            }
        }

        var products = await _productService.GetAllAsync();
        ViewData["ProductId"] = new SelectList(products, "ProductId", "Name", recipeVinhHnt.ProductId);
        ViewData["IngredientId"] = new SelectList(products, "ProductId", "Name", recipeVinhHnt.IngredientId);
        return View(recipeVinhHnt);
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();

        var entity = await _recipeService.GetByIdAsync(id.Value);
        if (entity == null) return NotFound();

        return View(entity);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var result = await _recipeService.DeleteAsync(id);
        if (result)
            return RedirectToAction(nameof(Index));

        return RedirectToAction(nameof(Delete), new { id });
    }
}
