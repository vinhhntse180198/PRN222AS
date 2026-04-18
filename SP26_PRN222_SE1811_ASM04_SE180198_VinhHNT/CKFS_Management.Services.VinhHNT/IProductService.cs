using CKFS_Management.Entities.VinhHNT;

namespace CKFS_Management.Services.VinhHNT;

public interface IProductService
{
    Task<List<ProductTaiLd>> GetActiveProductsAsync();
}
