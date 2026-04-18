using CKFS_Management.Entities.VinhHNT.Models;
using CKFS_Management.Repositories.VinhHNT.Base;
using CKFS_Management.Repositories.VinhHNT.DBContext;

namespace CKFS_Management.Repositories.VinhHNT;

public class ProductTaiLdRepository : GenericRepository<ProductTaiLd>
{
    public ProductTaiLdRepository() { }

    public ProductTaiLdRepository(CKFSDbContext context) => _context = context;
}
