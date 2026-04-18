using AutoMapper;
using CKFS_Management.Entities.VinhHNT.Models;
using CKFS_Management.Repositories.VinhHNT;
using CKFS_Management.Repositories.VinhHNT.Models;
using CKFS_Management.Services.VinhHNT.DTOs;
using CKFS_Management.Services.VinhHNT.Exceptions;

namespace CKFS_Management.Services.VinhHNT;

public class RecipeVinhHntService : IRecipeVinhHntService
{
    private readonly RecipesVinhHntRepository _recipeRepository;
    private readonly IMapper _mapper;

    public RecipeVinhHntService(IMapper mapper)
    {
        _recipeRepository ??= new();
        _mapper = mapper;
    }

    public async Task<int> CreateAsync(RecipeVinhHntCreatedDto request)
    {
        var entity = _mapper.Map<RecipeVinhHnt>(request);
        return await _recipeRepository.CreateAsync(entity);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var entity = await _recipeRepository.GetByIdAsync(id)
            ?? throw new NotFoundException("Recipe not found.");

        return await _recipeRepository.RemoveAsync(entity);
    }

    public async Task<List<RecipeVinhHntGetAllDto>> GetAllAsync()
    {
        var list = await _recipeRepository.GetAllAsync();
        return list.Select(r =>
        {
            var dto = _mapper.Map<RecipeVinhHnt, RecipeVinhHntGetAllDto>(r);
            dto.ProductName = r.Product?.Name;
            dto.IngredientName = r.Ingredient?.Name;
            return dto;
        }).ToList();
    }

    public async Task<RecipeVinhHnt?> GetByIdAsync(int id)
    {
        return await _recipeRepository.GetByIdAsync(id)
            ?? throw new NotFoundException("Recipe not found.");
    }

    public Task<PagedResult<RecipeVinhHntGetAllDto>> PaginateAsync(List<RecipeVinhHntGetAllDto> dtos, PagedRequest pagedRequest)
    {
        var page = pagedRequest.Page;
        var pageSize = pagedRequest.PageSize;
        int totalItems = dtos.Count;
        var items = dtos
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToList();

        return Task.FromResult(new PagedResult<RecipeVinhHntGetAllDto>
        {
            Items = items,
            TotalItems = totalItems,
            Page = page,
            PageSize = pageSize
        });
    }

    public async Task<List<RecipeVinhHntGetAllDto>> SearchAsync(RecipeVinhHntSearchOptions options)
    {
        var list = await _recipeRepository.SearchAsync(options);
        return list.Select(r =>
        {
            var dto = _mapper.Map<RecipeVinhHnt, RecipeVinhHntGetAllDto>(r);
            dto.ProductName = r.Product?.Name;
            dto.IngredientName = r.Ingredient?.Name;
            return dto;
        }).ToList();
    }

    public async Task<int> UpdateAsync(RecipeVinhHnt entity)
    {
        return await _recipeRepository.UpdateAsync(entity);
    }
}
