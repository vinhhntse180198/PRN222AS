using CKFS_Management.Entities.VinhHNT;
using CKFS_Management.Repositories.VinhHNT;

namespace CKFS_Management.Services.VinhHNT;

public class AccountService : IAccountService
{
    private readonly UserAccountRepository _repo;

    public AccountService(UserAccountRepository repo)
    {
        _repo = repo;
    }

    public async Task<UserAccount?> LoginAsync(string userName, string password)
    {
        var user = await _repo.GetByUserNameAndPasswordAsync(userName, password);
        if (user == null) return null;
        if (user.IsActive == false) return null;
        return user;
    }

    public async Task<UserAccount?> GetByUserNameAsync(string userName)
    {
        return await _repo.GetByUserNameAsync(userName);
    }
}
