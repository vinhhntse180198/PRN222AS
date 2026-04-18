using CKFS_Management.Repositories.VinhHNT.Models;
using CKFS_Management.Services.VinhHNT.DTOs;

namespace CKFS_Management.MVCWebApp.VinhHNT.ViewModels;

public class RecipeVinhHntPageViewModel
{
    public PagedResult<RecipeVinhHntGetAllDto> PagedResult { get; set; } = new();

    public RecipeVinhHntSearchOptions Option { get; set; } = new(null, null, null, null);

    public PagedRequest PagedRequest { get; set; } = new();
}
