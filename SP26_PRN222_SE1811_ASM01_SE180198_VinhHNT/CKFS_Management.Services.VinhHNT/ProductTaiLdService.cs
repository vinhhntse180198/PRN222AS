using CKFS_Management.Entities.VinhHNT.Models;
using CKFS_Management.Repositories.VinhHNT;

namespace CKFS_Management.Services.VinhHNT;

public class ProductTaiLdService
{
    private readonly ProductTaiLdRepository _productRepository;

    public ProductTaiLdService() => _productRepository ??= new();

    public async Task<List<ProductTaiLd>> GetAllAsync() => await _productRepository.GetAllAsync();
}
