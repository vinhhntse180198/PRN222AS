namespace CKFS_Management.Entities.VinhHNT;

public class Role
{
    public int RoleID { get; set; }
    public string? RoleName { get; set; }
    public string? Description { get; set; }

    public virtual ICollection<UserAccount> UserAccounts { get; set; } = new List<UserAccount>();
}
