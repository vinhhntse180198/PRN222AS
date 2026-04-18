using CKFS_Management.Entities.VinhHNT.Models;
using CKFS_Management.Repositories.VinhHNT;
using CKFS_Management.Services.VinhHNT.Interface;

namespace CKFS_Management.Services.VinhHNT;

public class UserAccountService : IAccountService
{
    private readonly UserAccountRepositories _userAccountRepositories;

    public UserAccountService() => _userAccountRepositories = new UserAccountRepositories();

    public async Task<UserAccount?> GetUserAsync(string userName, string password)
    {
        try
        {
            return await _userAccountRepositories.GetUserAsync(userName, password);
        }
        catch
        {
            throw new Exception("Error retrieving user.");
        }
    }

    public async Task<UserAccount?> LoginAsync(string email, string password)
    {
        var user = await _userAccountRepositories.GetUserByEmailAsync(email);
        if (user == null)
            return null;
        if (user.Password != password)
            throw new Exception("INCORRECT_PASSWORD");
        if (user.IsActive == false)
            throw new Exception("ACCOUNT_LOCKED");
        return user;
    }
}
