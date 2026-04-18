-- Run this script AFTER creating the database and running CKFS_Managements.sql (your schema).
-- Use database name that matches your ConnectionStrings (e.g. CKFS_Managements).

-- Ensure we have at least one role for UserAccounts
IF NOT EXISTS (SELECT 1 FROM roles)
BEGIN
    SET IDENTITY_INSERT roles ON;
    INSERT INTO roles (RoleID, role_name, description) VALUES (1, N'Admin', N'Administrator');
    SET IDENTITY_INSERT roles OFF;
END
GO

-- Ensure we have at least one product category for products_TaiLD
IF NOT EXISTS (SELECT 1 FROM product_categories)
BEGIN
    SET IDENTITY_INSERT product_categories ON;
    INSERT INTO product_categories (CategoryID, code, name, parent_id, status, created_at)
    VALUES (1, N'CAT001', N'Thực phẩm', NULL, N'Active', GETDATE());
    SET IDENTITY_INSERT product_categories OFF;
END
GO

-- Sample products for Recipes dropdown (products_TaiLD)
IF NOT EXISTS (SELECT 1 FROM products_TaiLD)
BEGIN
    SET IDENTITY_INSERT products_TaiLD ON;
    INSERT INTO products_TaiLD (ProductID, code, name, CategoryID, product_type, base_unit, standard_cost, status, created_at)
    VALUES
        (1, N'P001', N'Bánh mì', 1, N'Food', N'cái', 15000, N'Active', GETDATE()),
        (2, N'P002', N'Sữa tươi', 1, N'Food', N'ml', 12000, N'Active', GETDATE()),
        (3, N'P003', N'Trứng', 1, N'Food', N'quả', 3500, N'Active', GETDATE()),
        (4, N'P004', N'Bột mì', 1, N'Ingredient', N'g', 500, N'Active', GETDATE());
    SET IDENTITY_INSERT products_TaiLD OFF;
END
GO

-- Sample user for login (Email: admin@example.com, Password: 123456)
IF NOT EXISTS (SELECT 1 FROM UserAccounts WHERE Email = N'admin@example.com')
BEGIN
    SET IDENTITY_INSERT UserAccounts ON;
    INSERT INTO UserAccounts (UserAccountID, UserName, Password, FullName, Email, Phone, EmployeeCode, RoleId, IsActive, CreatedDate)
    VALUES (1, N'admin', N'123456', N'Administrator', N'admin@example.com', N'0900000001', N'EMP001', 1, 1, GETDATE());
    SET IDENTITY_INSERT UserAccounts OFF;
    PRINT N'Created user: admin@example.com / 123456';
END
GO

PRINT N'Insert data completed. Login: admin@example.com / 123456';
GO
