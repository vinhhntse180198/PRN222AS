using CKFS_Management.Entities.VinhHNT.Models;
using CKFS_Management.Repositories.VinhHNT.Base;
using CKFS_Management.Repositories.VinhHNT.DBContext;
using Microsoft.EntityFrameworkCore;

namespace CKFS_Management.Repositories.VinhHNT;

public class UserAccountRepositories : GenericRepository<UserAccount>
{
    public UserAccountRepositories()
    {
    }

    public UserAccountRepositories(CKFS_ManagementContext context) => _context = context;

    public async Task<UserAccount?> GetUserAsync(string userName, string password)
    {
        return await _context.UserAccounts
            .FirstOrDefaultAsync(c => c.Email == userName && c.Password == password);
    }

    public async Task<UserAccount?> GetUserByEmailAsync(string email)
    {
        return await _context.UserAccounts
            .FirstOrDefaultAsync(u => u.Email == email);
    }
}
