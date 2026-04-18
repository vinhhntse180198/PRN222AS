#nullable disable
using System;
using CKFS_Management.Entities.VinhHNT.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace CKFS_Management.Repositories.VinhHNT.DBContext;

public class CKFS_ManagementContext : DbContext
{
    /// <summary>
    /// Đặt true nếu database dùng tên cột snake_case (product_id, recipe_id...).
    /// Đặt false nếu database dùng PascalCase (ProductID, RecipeID...) như trong SSMS của bạn.
    /// </summary>
    private const bool UseSnakeCaseColumns = false;

    public CKFS_ManagementContext()
    {
    }

    public CKFS_ManagementContext(DbContextOptions<CKFS_ManagementContext> options)
        : base(options)
    {
    }

    public static string GetConnectionString(string connectionStringName)
    {
        var config = new ConfigurationBuilder()
            .SetBasePath(AppDomain.CurrentDomain.BaseDirectory)
            .AddJsonFile("appsettings.json")
            .Build();
        return config.GetConnectionString(connectionStringName) ?? "";
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
            optionsBuilder
                .UseSqlServer(GetConnectionString("DefaultConnection"))
                .UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking);
    }

    public virtual DbSet<Role> Roles { get; set; }
    public virtual DbSet<UserAccount> UserAccounts { get; set; }
    public virtual DbSet<ProductCategory> ProductCategories { get; set; }
    public virtual DbSet<ProductTaiLd> ProductsTaiLd { get; set; }
    public virtual DbSet<RecipeVinhHnt> RecipesVinhHnt { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasKey(e => e.RoleId);
            entity.ToTable("roles");
            entity.Property(e => e.RoleId).HasColumnName("RoleID");
            entity.Property(e => e.RoleName).HasColumnName("role_name").HasMaxLength(50);
            entity.Property(e => e.Description).HasColumnName("description").HasMaxLength(255);
        });

        modelBuilder.Entity<UserAccount>(entity =>
        {
            entity.HasKey(e => e.UserAccountId);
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
            entity.HasOne(d => d.Role)
                .WithMany(p => p.UserAccounts)
                .HasForeignKey(d => d.RoleId)
                .HasConstraintName("FK_UserAccounts_roles");
        });

        modelBuilder.Entity<ProductCategory>(entity =>
        {
            entity.HasKey(e => e.CategoryId);
            entity.ToTable("product_categories");
            entity.Property(e => e.CategoryId).HasColumnName(UseSnakeCaseColumns ? "category_id" : "CategoryID");
            entity.Property(e => e.Code).HasColumnName("code").HasMaxLength(50);
            entity.Property(e => e.Name).HasColumnName("name").HasMaxLength(255);
            entity.Property(e => e.ParentId).HasColumnName("parent_id");
            entity.Property(e => e.Status).HasColumnName("status").HasMaxLength(50);
            entity.Property(e => e.CreatedAt).HasColumnName("created_at").HasColumnType("datetime");
            entity.HasOne(d => d.Parent)
                .WithMany(p => p.InverseParent)
                .HasForeignKey(d => d.ParentId)
                .HasConstraintName("FK_product_categories_parent");
        });

        modelBuilder.Entity<ProductTaiLd>(entity =>
        {
            entity.HasKey(e => e.ProductId);
            entity.ToTable("products_TaiLD");
            entity.Property(e => e.ProductId).HasColumnName(UseSnakeCaseColumns ? "product_id" : "ProductID");
            entity.Property(e => e.Code).HasColumnName("code").HasMaxLength(50);
            entity.Property(e => e.Name).HasColumnName("name").HasMaxLength(255);
            entity.Property(e => e.CategoryId).HasColumnName(UseSnakeCaseColumns ? "category_id" : "CategoryID");
            entity.Property(e => e.ProductType).HasColumnName("product_type").HasMaxLength(50);
            entity.Property(e => e.BaseUnit).HasColumnName("base_unit").HasMaxLength(50);
            entity.Property(e => e.StandardCost).HasColumnName("standard_cost").HasColumnType("decimal(18,2)");
            entity.Property(e => e.Status).HasColumnName("status").HasMaxLength(50);
            entity.Property(e => e.CreatedAt).HasColumnName("created_at").HasColumnType("datetime");
            entity.HasOne(d => d.Category)
                .WithMany(p => p.ProductsTaiLd)
                .HasForeignKey(d => d.CategoryId)
                .HasConstraintName("FK_products_TaiLD_product_categories");
        });

        modelBuilder.Entity<RecipeVinhHnt>(entity =>
        {
            entity.HasKey(e => e.RecipeId);
            entity.ToTable("recipes_VinhHNT");
            entity.Property(e => e.RecipeId).HasColumnName(UseSnakeCaseColumns ? "recipe_id" : "RecipeID");
            entity.Property(e => e.ProductId).HasColumnName(UseSnakeCaseColumns ? "product_id" : "ProductID");
            entity.Property(e => e.IngredientId).HasColumnName(UseSnakeCaseColumns ? "ingredient_id" : "IngredientID");
            entity.Property(e => e.Quantity).HasColumnName("quantity").HasColumnType("decimal(18,2)");
            entity.Property(e => e.Unit).HasColumnName("unit").HasMaxLength(50);
            entity.Property(e => e.Version).HasColumnName("version");
            entity.Property(e => e.CreatedAt).HasColumnName("created_at").HasColumnType("datetime");
            entity.HasOne(d => d.Product)
                .WithMany(p => p.RecipesAsProduct)
                .HasForeignKey(d => d.ProductId)
                .HasConstraintName("FK_recipes_VinhHNT_Product");
            entity.HasOne(d => d.Ingredient)
                .WithMany(p => p.RecipesAsIngredient)
                .HasForeignKey(d => d.IngredientId)
                .HasConstraintName("FK_recipes_VinhHNT_Ingredient");
        });
    }
}
