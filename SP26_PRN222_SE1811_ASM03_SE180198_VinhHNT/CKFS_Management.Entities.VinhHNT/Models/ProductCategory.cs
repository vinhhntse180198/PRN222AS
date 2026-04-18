#nullable disable
using System.ComponentModel.DataAnnotations.Schema;

namespace CKFS_Management.Entities.VinhHNT.Models;

[Table("product_categories")]
public class ProductCategory
{
    [Column("CategoryID")]
    public int CategoryId { get; set; }
    [Column("code")]
    public string Code { get; set; }
    [Column("name")]
    public string Name { get; set; }
    [Column("parent_id")]
    public int? ParentId { get; set; }
    [Column("status")]
    public string Status { get; set; }
    [Column("created_at")]
    public DateTime? CreatedAt { get; set; }

    public virtual ProductCategory Parent { get; set; }
    public virtual ICollection<ProductCategory> InverseParent { get; set; } = new List<ProductCategory>();
    public virtual ICollection<ProductTaiLd> ProductsTaiLd { get; set; } = new List<ProductTaiLd>();
}
