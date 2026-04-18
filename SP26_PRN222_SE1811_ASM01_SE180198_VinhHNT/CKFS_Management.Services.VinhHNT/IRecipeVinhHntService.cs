using CKFS_Management.Entities.VinhHNT.Models;
using CKFS_Management.Repositories.VinhHNT.Models;
using CKFS_Management.Services.VinhHNT.DTOs;

namespace CKFS_Management.Services.VinhHNT;

public interface IRecipeVinhHntService
{
    Task<List<RecipeVinhHntGetAllDto>> GetAllAsync();

    Task<RecipeVinhHnt?> GetByIdAsync(int id);

    Task<List<RecipeVinhHntGetAllDto>> SearchAsync(RecipeVinhHntSearchOptions options);

    Task<int> CreateAsync(RecipeVinhHntCreatedDto request);

    Task<int> UpdateAsync(RecipeVinhHnt entity);

    Task<bool> DeleteAsync(int id);

    Task<PagedResult<RecipeVinhHntGetAllDto>> PaginateAsync(List<RecipeVinhHntGetAllDto> dtos, PagedRequest pagedRequest);
}
