using CKFS_Management.Entities.VinhHNT.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace CKFS_Management.Repositories.VinhHNT.DBContext;

public partial class CKFSDbContext : DbContext
{
    public CKFSDbContext()
    {
    }

    public CKFSDbContext(DbContextOptions<CKFSDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<RecipeVinhHnt> RecipesVinhHnt { get; set; }

    public virtual DbSet<ProductTaiLd> ProductsTaiLd { get; set; }

    public virtual DbSet<UserAccount> UserAccounts { get; set; }

    public static string GetConnectionString(string connectionStringName)
    {
        var config = new ConfigurationBuilder()
            .SetBasePath(AppDomain.CurrentDomain.BaseDirectory)
            .AddJsonFile("appsettings.json")
            .Build();

        var connectionString = config.GetConnectionString(connectionStringName);
        return connectionString ?? throw new InvalidOperationException("Connection string not found.");
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        => optionsBuilder.UseSqlServer(GetConnectionString("DefaultConnection")).UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking);

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ProductTaiLd>(entity =>
        {
            entity.HasKey(e => e.ProductId).HasName("PK__products_TaiLD");
            entity.ToTable("products_TaiLD");
            entity.Property(e => e.ProductId).HasColumnName("ProductID");
            entity.Property(e => e.Code).HasColumnName("code").HasMaxLength(50);
            entity.Property(e => e.Name).HasColumnName("name").HasMaxLength(255);
            entity.Property(e => e.CategoryId).HasColumnName("CategoryID");
            entity.Property(e => e.ProductType).HasColumnName("product_type").HasMaxLength(50);
            entity.Property(e => e.BaseUnit).HasColumnName("base_unit").HasMaxLength(50);
            entity.Property(e => e.StandardCost).HasColumnName("standard_cost").HasColumnType("decimal(18, 2)");
            entity.Property(e => e.Status).HasColumnName("status").HasMaxLength(50);
            entity.Property(e => e.CreatedAt).HasColumnName("created_at").HasColumnType("datetime");
        });

        modelBuilder.Entity<RecipeVinhHnt>(entity =>
        {
            entity.HasKey(e => e.RecipeId).HasName("PK__recipes_VinhHNT");
            entity.ToTable("recipes_VinhHNT");
            entity.Property(e => e.RecipeId).HasColumnName("RecipeID");
            entity.Property(e => e.ProductId).HasColumnName("ProductID");
            entity.Property(e => e.IngredientId).HasColumnName("IngredientID");
            entity.Property(e => e.Quantity).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.Unit).HasMaxLength(50);
            entity.Property(e => e.CreatedAt).HasColumnName("created_at").HasColumnType("datetime");

            entity.HasOne(d => d.Product)
                .WithMany(p => p.RecipeVinhHntProducts)
                .HasForeignKey(d => d.ProductId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_recipes_VinhHNT_products_TaiLD_Product");

            entity.HasOne(d => d.Ingredient)
                .WithMany(p => p.RecipeVinhHntIngredients)
                .HasForeignKey(d => d.IngredientId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_recipes_VinhHNT_products_TaiLD_Ingredient");
        });

        modelBuilder.Entity<UserAccount>(entity =>
        {
            entity.HasKey(e => e.UserAccountId).HasName("PK_UserAccounts");
            entity.ToTable("UserAccounts");
            entity.Property(e => e.UserAccountId).HasColumnName("UserAccountID");
            entity.Property(e => e.UserName).HasMaxLength(100);
            entity.Property(e => e.Password).HasMaxLength(255);
            entity.Property(e => e.FullName).HasMaxLength(255);
            entity.Property(e => e.Email).HasMaxLength(255);
            entity.Property(e => e.Phone).HasMaxLength(50);
            entity.Property(e => e.EmployeeCode).HasMaxLength(50);
            entity.Property(e => e.BusinessRole).HasMaxLength(50);
            entity.Property(e => e.CreatedDate).HasColumnType("datetime");
            entity.Property(e => e.ModifiedDate).HasColumnType("datetime");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
