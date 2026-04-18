-- Chạy script CKFS_Managements.sql trước để tạo database và bảng.
-- Sau đó chạy script này để thêm Role và tài khoản mẫu (Admin, Staff, User).

-- 1. Thêm các Role (role_name phải đúng: Admin, Staff, User để phân quyền)
IF NOT EXISTS (SELECT 1 FROM roles WHERE role_name = N'Admin')
    INSERT INTO roles (role_name, description) VALUES (N'Admin', N'Quản trị viên - toàn quyền');

IF NOT EXISTS (SELECT 1 FROM roles WHERE role_name = N'Staff')
    INSERT INTO roles (role_name, description) VALUES (N'Staff', N'Nhân viên - thêm/sửa công thức, không xóa');

IF NOT EXISTS (SELECT 1 FROM roles WHERE role_name = N'User')
    INSERT INTO roles (role_name, description) VALUES (N'User', N'Người dùng - chỉ xem danh sách và chi tiết');

-- 2. Tài khoản mẫu (mật khẩu plain text để test; nên đổi sang hash khi production)
-- Admin: admin / 123
IF NOT EXISTS (SELECT 1 FROM UserAccounts WHERE UserName = N'admin')
    INSERT INTO UserAccounts (UserName, Password, FullName, Email, Phone, RoleId, IsActive, CreatedDate)
    SELECT N'admin', N'123', N'Administrator', N'admin@ckfs.local', N'0123456789', RoleID, 1, GETDATE()
    FROM roles WHERE role_name = N'Admin';

-- Staff: staff / 123
IF NOT EXISTS (SELECT 1 FROM UserAccounts WHERE UserName = N'staff')
    INSERT INTO UserAccounts (UserName, Password, FullName, Email, Phone, RoleId, IsActive, CreatedDate)
    SELECT N'staff', N'123', N'Staff User', N'staff@ckfs.local', N'0987654321', RoleID, 1, GETDATE()
    FROM roles WHERE role_name = N'Staff';

-- User: user / 123
IF NOT EXISTS (SELECT 1 FROM UserAccounts WHERE UserName = N'user')
    INSERT INTO UserAccounts (UserName, Password, FullName, Email, Phone, RoleId, IsActive, CreatedDate)
    SELECT N'user', N'123', N'Normal User', N'user@ckfs.local', N'0111222333', RoleID, 1, GETDATE()
    FROM roles WHERE role_name = N'User';
