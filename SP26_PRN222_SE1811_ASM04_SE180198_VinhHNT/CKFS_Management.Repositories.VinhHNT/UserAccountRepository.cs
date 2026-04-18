using CKFS_Management.Entities.VinhHNT;
using CKFS_Management.Repositories.VinhHNT.Base;
using Microsoft.EntityFrameworkCore;

namespace CKFS_Management.Repositories.VinhHNT;

public class UserAccountRepository : GenericRepository<UserAccount>
{
    public UserAccountRepository(CKFSDbContext context) : base(context) { }

    public async Task<UserAccount?> GetByUserNameAndPasswordAsync(string userName, string password)
    {
        return await Context.UserAccounts
            .Include(u => u.Role)
            .FirstOrDefaultAsync(u => u.UserName == userName && u.Password == password);
    }

    public async Task<UserAccount?> GetByUserNameAsync(string userName)
    {
        return await Context.UserAccounts
            .Include(u => u.Role)
            .FirstOrDefaultAsync(u => u.UserName == userName);
    }
}
