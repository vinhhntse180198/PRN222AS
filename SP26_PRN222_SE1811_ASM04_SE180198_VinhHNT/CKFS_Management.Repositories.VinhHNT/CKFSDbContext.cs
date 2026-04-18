using CKFS_Management.Entities.VinhHNT;
using Microsoft.EntityFrameworkCore;

namespace CKFS_Management.Repositories.VinhHNT;

public class CKFSDbContext : DbContext
{
    public CKFSDbContext(DbContextOptions<CKFSDbContext> options) : base(options) { }

    public virtual DbSet<Role> Roles { get; set; }
    public virtual DbSet<StoreDungNt> StoresDungNt { get; set; }
    public virtual DbSet<UserAccount> UserAccounts { get; set; }
    public virtual DbSet<ProductCategory> ProductCategories { get; set; }
    public virtual DbSet<ProductTaiLd> ProductsTaiLd { get; set; }
    public virtual DbSet<RecipeVinhHnt> RecipesVinhHnt { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Role>(entity =>
        {
            entity.ToTable("roles");
            entity.HasKey(e => e.RoleID);
            entity.Property(e => e.RoleID).HasColumnName("RoleID");
            entity.Property(e => e.RoleName).HasColumnName("role_name").HasMaxLength(50);
            entity.Property(e => e.Description).HasColumnName("description").HasMaxLength(255);
        });

        modelBuilder.Entity<StoreDungNt>(entity =>
        {
            entity.ToTable("stores_DungNT");
            entity.HasKey(e => e.StoreID);
            entity.Property(e => e.StoreID).HasColumnName("StoreID");
            entity.Property(e => e.Code).HasColumnName("code").HasMaxLength(50);
            entity.Property(e => e.Name).HasColumnName("name").HasMaxLength(255);
            entity.Property(e => e.Type).HasColumnName("type").HasMaxLength(50);
            entity.Property(e => e.LocationID).HasColumnName("LocationID");
            entity.Property(e => e.Address).HasColumnName("address").HasMaxLength(255);
            entity.Property(e => e.ContactName).HasColumnName("contact_name").HasMaxLength(255);
            entity.Property(e => e.ContactPhone).HasColumnName("contact_phone").HasMaxLength(50);
            entity.Property(e => e.Status).HasColumnName("status").HasMaxLength(50);
            entity.Property(e => e.CreatedAt).HasColumnName("created_at");
            entity.Property(e => e.UpdatedAt).HasColumnName("updated_at");
        });

        modelBuilder.Entity<UserAccount>(entity =>
        {
            entity.ToTable("UserAccounts");
            entity.HasKey(e => e.UserAccountID);
            entity.Property(e => e.UserAccountID).HasColumnName("UserAccountID");
            entity.Property(e => e.UserName).HasColumnName("UserName").HasMaxLength(100);
            entity.Property(e => e.Password).HasColumnName("Password").HasMaxLength(255);
            entity.Property(e => e.FullName).HasColumnName("FullName").HasMaxLength(255);
            entity.Property(e => e.Email).HasColumnName("Email").HasMaxLength(255);
            entity.Property(e => e.Phone).HasColumnName("Phone").HasMaxLength(50);
            entity.Property(e => e.EmployeeCode).HasColumnName("EmployeeCode").HasMaxLength(50);
            entity.Property(e => e.RoleId).HasColumnName("RoleId");
            entity.Property(e => e.StoreID).HasColumnName("StoreID");
            entity.Property(e => e.BusinessRole).HasColumnName("BusinessRole").HasMaxLength(50);
            entity.Property(e => e.IsActive).HasColumnName("IsActive");
            entity.Property(e => e.CreatedDate).HasColumnName("CreatedDate");
            entity.Property(e => e.ModifiedDate).HasColumnName("ModifiedDate");
            entity.HasOne(d => d.Role).WithMany(p => p.UserAccounts).HasForeignKey(d => d.RoleId);
            entity.HasOne(d => d.Store).WithMany(p => p.UserAccounts).HasForeignKey(d => d.StoreID);
        });

        modelBuilder.Entity<ProductCategory>(entity =>
        {
            entity.ToTable("product_categories");
            entity.HasKey(e => e.CategoryID);
            entity.Property(e => e.CategoryID).HasColumnName("CategoryID");
            entity.Property(e => e.Code).HasColumnName("code").HasMaxLength(50);
            entity.Property(e => e.Name).HasColumnName("name").HasMaxLength(255);
            entity.Property(e => e.ParentId).HasColumnName("parent_id");
            entity.Property(e => e.Status).HasColumnName("status").HasMaxLength(50);
            entity.Property(e => e.CreatedAt).HasColumnName("created_at");
            entity.HasOne(d => d.Parent).WithMany(p => p.InverseParent).HasForeignKey(d => d.ParentId);
        });

        modelBuilder.Entity<ProductTaiLd>(entity =>
        {
            entity.ToTable("products_TaiLD");
            entity.HasKey(e => e.ProductID);
            entity.Property(e => e.ProductID).HasColumnName("ProductID");
            entity.Property(e => e.Code).HasColumnName("code").HasMaxLength(50);
            entity.Property(e => e.Name).HasColumnName("name").HasMaxLength(255);
            entity.Property(e => e.CategoryID).HasColumnName("CategoryID");
            entity.Property(e => e.ProductType).HasColumnName("product_type").HasMaxLength(50);
            entity.Property(e => e.BaseUnit).HasColumnName("base_unit").HasMaxLength(50);
            entity.Property(e => e.StandardCost).HasColumnName("standard_cost").HasPrecision(18, 2);
            entity.Property(e => e.Status).HasColumnName("status").HasMaxLength(50);
            entity.Property(e => e.CreatedAt).HasColumnName("created_at");
            entity.HasOne(d => d.Category).WithMany(p => p.Products).HasForeignKey(d => d.CategoryID);
        });

        modelBuilder.Entity<RecipeVinhHnt>(entity =>
        {
            entity.ToTable("recipes_VinhHNT");
            entity.HasKey(e => e.RecipeID);
            entity.Property(e => e.RecipeID).HasColumnName("RecipeID");
            entity.Property(e => e.ProductID).HasColumnName("ProductID");
            entity.Property(e => e.IngredientID).HasColumnName("IngredientID");
            entity.Property(e => e.Quantity).HasColumnName("quantity").HasPrecision(18, 2);
            entity.Property(e => e.Unit).HasColumnName("unit").HasMaxLength(50);
            entity.Property(e => e.Version).HasColumnName("version");
            entity.Property(e => e.CreatedAt).HasColumnName("created_at");
            entity.HasOne(d => d.Product).WithMany(p => p.RecipesAsProduct).HasForeignKey(d => d.ProductID);
            entity.HasOne(d => d.Ingredient).WithMany(p => p.RecipesAsIngredient).HasForeignKey(d => d.IngredientID);
        });
    }
}
