using CKFS_Management.Entities.VinhHNT;
using CKFS_Management.Repositories.VinhHNT.Base;
using Microsoft.EntityFrameworkCore;

namespace CKFS_Management.Repositories.VinhHNT;

public class ProductRepository : GenericRepository<ProductTaiLd>
{
    public ProductRepository(CKFSDbContext context) : base(context) { }

    public async Task<List<ProductTaiLd>> GetActiveProductsAsync()
    {
        return await Context.ProductsTaiLd
            .Where(p => p.Status != "Inactive")
            .OrderBy(p => p.Name)
            .ToListAsync();
    }
}
