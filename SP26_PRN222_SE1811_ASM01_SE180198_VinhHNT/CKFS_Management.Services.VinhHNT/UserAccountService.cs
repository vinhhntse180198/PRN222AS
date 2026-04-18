using CKFS_Management.Entities.VinhHNT.Models;
using CKFS_Management.Repositories.VinhHNT;
using CKFS_Management.Services.VinhHNT.DTOs;

namespace CKFS_Management.Services.VinhHNT;

public class UserAccountService
{
    private readonly UserAccountRepository _accountRepository;

    public UserAccountService() => _accountRepository ??= new();

    public async Task<UserAccount?> LoginAsync(LoginRequest request)
    {
        var user = await _accountRepository.GetUserWithEmailAndPasswordAsync(request.Email, request.Password);
        return user;
    }
}
