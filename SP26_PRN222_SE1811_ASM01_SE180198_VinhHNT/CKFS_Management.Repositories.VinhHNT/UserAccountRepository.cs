using CKFS_Management.Entities.VinhHNT.Models;
using CKFS_Management.Repositories.VinhHNT.Base;
using CKFS_Management.Repositories.VinhHNT.DBContext;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace CKFS_Management.Repositories.VinhHNT;

public class UserAccountRepository : GenericRepository<UserAccount>
{
    private readonly DbSet<UserAccount> _userAccountsDbSet;
    private readonly PasswordHasher<UserAccount> _passwordHasher = new();

    public UserAccountRepository()
    {
        _userAccountsDbSet = _context.UserAccounts;
    }

    public UserAccountRepository(CKFSDbContext context) : base(context)
    {
        _context = context;
        _userAccountsDbSet = _context.UserAccounts;
    }

    public async Task<UserAccount?> GetUserWithEmailAndPasswordAsync(string email, string password)
    {
        var user = await _userAccountsDbSet
            .FirstOrDefaultAsync(u => u.Email == email);
        if (user == null) return null;

        try
        {
            if (_passwordHasher.VerifyHashedPassword(user, user.Password ?? "", password) == PasswordVerificationResult.Failed)
                return null;
        }
        catch (FormatException)
        {
            if (user.Password != password)
                return null;
        }

        return user;
    }
}
