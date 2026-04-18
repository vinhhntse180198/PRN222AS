using AutoMapper;
using CKFS_Management.Entities.VinhHNT.Models;
using CKFS_Management.Services.VinhHNT.DTOs;

namespace CKFS_Management.Services.VinhHNT.MapperProfiles;

public class RecipeVinhHntProfile : Profile
{
    public RecipeVinhHntProfile()
    {
        CreateMap<RecipeVinhHntCreatedDto, RecipeVinhHnt>(MemberList.None);
        CreateMap<RecipeVinhHnt, RecipeVinhHntGetAllDto>(MemberList.None);
    }
}
