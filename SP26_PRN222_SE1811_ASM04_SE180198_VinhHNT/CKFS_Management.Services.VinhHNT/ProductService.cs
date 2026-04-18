using CKFS_Management.Entities.VinhHNT;
using CKFS_Management.Repositories.VinhHNT;

namespace CKFS_Management.Services.VinhHNT;

public class ProductService : IProductService
{
    private readonly ProductRepository _repo;

    public ProductService(ProductRepository repo)
    {
        _repo = repo;
    }

    public async Task<List<ProductTaiLd>> GetActiveProductsAsync()
    {
        return await _repo.GetActiveProductsAsync();
    }
}
