using CKFS_Management.Entities.VinhHNT;

namespace CKFS_Management.Services.VinhHNT;

public interface IAccountService
{
    Task<UserAccount?> LoginAsync(string userName, string password);
    Task<UserAccount?> GetByUserNameAsync(string userName);
}
