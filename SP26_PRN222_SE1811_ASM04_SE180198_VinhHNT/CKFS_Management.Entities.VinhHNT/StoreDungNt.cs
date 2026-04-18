using System.ComponentModel.DataAnnotations;

namespace CKFS_Management.Entities.VinhHNT;

public class StoreDungNt
{
    public int StoreID { get; set; }
    [Required(ErrorMessage = "Store Name is required")]
    public string? Code { get; set; }
    [Required(ErrorMessage = "Code Name is required")]
    public string? Name { get; set; }
    [Required(ErrorMessage = "Name Name is required")]
    public string? Type { get; set; }
    [Required(ErrorMessage = "Type Name is required")]
    public int? LocationID { get; set; }
    [Required(ErrorMessage = "Location Name is required")]
    public string? Address { get; set; }
    [Required(ErrorMessage = "Address Name is required")]
    public string? ContactName { get; set; }
    [Required(ErrorMessage = "ContactName Name is required")]
    public string? ContactPhone { get; set; }
    [Required(ErrorMessage = "ContactPhone Name is required")]
    public string? Status { get; set; }
    [Required(ErrorMessage = "Status Name is required")]
    public DateTime? CreatedAt { get; set; }
    [Required(ErrorMessage = "CreatedAt Name is required")]
    public DateTime? UpdatedAt { get; set; }
    [Required(ErrorMessage = "UpdatedAt Name is required")]

    public virtual ICollection<UserAccount> UserAccounts { get; set; } = new List<UserAccount>();
}
