namespace CKFS_Management.Entities.VinhHNT;

public class UserAccount
{
    public int UserAccountID { get; set; }
    public string? UserName { get; set; }
    public string? Password { get; set; }
    public string? FullName { get; set; }
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public string? EmployeeCode { get; set; }
    public int? RoleId { get; set; }
    public int? StoreID { get; set; }
    public string? BusinessRole { get; set; }
    public bool? IsActive { get; set; }
    public DateTime? CreatedDate { get; set; }
    public DateTime? ModifiedDate { get; set; }

    public virtual Role? Role { get; set; }
    public virtual StoreDungNt? Store { get; set; }
}
