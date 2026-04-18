-- Script tạo lại các bảng dùng bởi Recipes (VinhHNT)
-- Chạy trong database CKFS_Management khi bảng chưa có hoặc cần đúng tên cột.
--
-- Trong code (CKFS_ManagementContext.cs) có hằng UseSnakeCaseColumns:
--   UseSnakeCaseColumns = true  -> code dùng cột: product_id, recipe_id, category_id (snake_case).
--   UseSnakeCaseColumns = false -> code dùng cột: ProductID, RecipeID, CategoryID (PascalCase, đúng script gốc).
-- Nếu lỗi "Invalid column name 'ProductID'" thì DB đang dùng snake_case -> giữ UseSnakeCaseColumns = true.
-- Nếu lỗi "Invalid column name 'product_id'" thì đổi UseSnakeCaseColumns = false.

USE CKFS_Management;
GO

-- Bảng product_categories (nếu chưa có)
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'product_categories')
BEGIN
    CREATE TABLE [product_categories] (
        [CategoryID] INT PRIMARY KEY IDENTITY(1,1),
        [code] NVARCHAR(50),
        [name] NVARCHAR(255),
        [parent_id] INT,
        [status] NVARCHAR(50),
        [created_at] DATETIME
    );
END
GO

-- Bảng products_TaiLD (nếu chưa có)
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'products_TaiLD')
BEGIN
    CREATE TABLE [products_TaiLD] (
        [ProductID] INT PRIMARY KEY IDENTITY(1,1),
        [code] NVARCHAR(50),
        [name] NVARCHAR(255),
        [CategoryID] INT,
        [product_type] NVARCHAR(50),
        [base_unit] NVARCHAR(50),
        [standard_cost] DECIMAL(18,2),
        [status] NVARCHAR(50),
        [created_at] DATETIME,
        CONSTRAINT FK_products_TaiLD_category FOREIGN KEY (CategoryID) REFERENCES product_categories(CategoryID)
    );
END
GO

-- Bảng recipes_VinhHNT (nếu chưa có)
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'recipes_VinhHNT')
BEGIN
    CREATE TABLE [recipes_VinhHNT] (
        [RecipeID] INT PRIMARY KEY IDENTITY(1,1),
        [ProductID] INT,
        [IngredientID] INT,
        [quantity] DECIMAL(18,2),
        [unit] NVARCHAR(50),
        [version] INT,
        [created_at] DATETIME,
        CONSTRAINT FK_recipes_Product FOREIGN KEY (ProductID) REFERENCES products_TaiLD(ProductID),
        CONSTRAINT FK_recipes_Ingredient FOREIGN KEY (IngredientID) REFERENCES products_TaiLD(ProductID)
    );
END
GO

-- Kiểm tra tên cột thực tế trong DB (chạy để xem và so với code):
-- SELECT COLUMN_NAME FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'recipes_VinhHNT';
-- SELECT COLUMN_NAME FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'products_TaiLD';
-- SELECT COLUMN_NAME FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'product_categories';
