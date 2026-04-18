# CKFS Management - Recipes Module (VinhHNT)

Bài làm theo cấu trúc và chức năng bài mẫu SP26_PRN222_SE1811_ASM03 (Glass Store - NamNH), áp dụng cho **Recipes** và database CKFS.

## Cấu trúc solution

- **CKFS_Management.Entities.VinhHNT**: Các model (RecipeVinhHnt, ProductTaiLd, UserAccount, Role, ProductCategory).
- **CKFS_Management.Repositories.VinhHNT**: DbContext, GenericRepository, RecipesVinhHntRepositories, UserAccountRepositories.
- **CKFS_Management.Services.VinhHNT**: IRecipesVinhHntService, RecipesVinhHntService, IAccountService, UserAccountService.
- **CKFS_Management.WorkerService.VinhHNT**: Worker Service ghi log recipes ra file mỗi 5 giây.

## Chức năng (giống bài mẫu)

| Chức năng | Mô tả |
|-----------|--------|
| **Recipes CRUD** | Create, Read, Update, Delete công thức (recipes_VinhHNT). |
| **Search** | Tìm theo tên sản phẩm, tên nguyên liệu, đơn vị. |
| **Account** | GetUserAsync(UserName, Password), LoginAsync(Email, Password) với kiểm tra INCORRECT_PASSWORD, ACCOUNT_LOCKED. |
| **Worker** | Mỗi 5 giây ghi toàn bộ recipes (JSON) vào `%LocalAppData%\CKFS_Management\DataLog_Recipes_VinhHNT.txt`. |

---

# Hướng dẫn chạy trong C#

## Cách 1: Chạy bằng Visual Studio

1. **Mở solution**
   - Mở **Visual Studio** (hoặc **Visual Studio Code** với C# extension).
   - **File** → **Open** → **Project/Solution**.
   - Chọn file **`SP26_PRN222_SE1811_ASM03_SE180198_VinhHNT.sln`** trong thư mục dự án.

2. **Chọn project khởi động**
   - Trong **Solution Explorer**, chuột phải vào project **CKFS_Management.WorkerService.VinhHNT**.
   - Chọn **Set as Startup Project** (hoặc **Đặt làm Dự án Khởi động**).

3. **Chạy**
   - Nhấn **F5** (Run với Debug) hoặc **Ctrl+F5** (Run không Debug).
   - Ứng dụng chạy trong cửa sổ console; mỗi 5 giây ghi recipes ra file.
   - **Dừng**: nhấn **Shift+F5** hoặc đóng cửa sổ console.

## Cách 2: Chạy bằng Terminal (PowerShell / CMD)

1. Mở **PowerShell** hoặc **CMD**.
2. Di chuyển vào thư mục dự án:
   ```powershell
   cd e:\PRN222\SP26_PRN222_SE1811_ASM03_SE180198_VinhHNT
   ```
3. Build (lần đầu hoặc sau khi sửa code):
   ```powershell
   dotnet build SP26_PRN222_SE1811_ASM03_SE180198_VinhHNT.sln
   ```
4. Chạy Worker:
   ```powershell
   dotnet run --project CKFS_Management.WorkerService.VinhHNT
   ```
5. **Dừng**: nhấn **Ctrl+C** trong cửa sổ terminal.

---

# Hướng dẫn chạy dự án (chuẩn bị database)

## Bước 1: Chuẩn bị môi trường

- Cài **.NET 8 SDK**: https://dotnet.microsoft.com/download/dotnet/8.0  
- Cài **SQL Server** (LocalDB, Express hoặc Full) và mở **SQL Server Management Studio (SSMS)** hoặc Azure Data Studio.

## Bước 2: Tạo database

1. Mở SSMS (hoặc công cụ SQL tương đương), kết nối tới SQL Server.
2. Tạo database mới:
   - Chuột phải **Databases** → **New Database**.
   - Đặt tên: **CKFS_Managements** (có chữ **s** ở cuối, khớp với `appsettings.json`). → OK.
3. Chọn database **CKFS_Managements**, mở **New Query** và dán toàn bộ nội dung file **CKFS_Managements.sql** (script tạo bảng: roles, UserAccounts, product_categories, products_TaiLD, recipes_VinhHNT, ...).
4. Nhấn **Execute** (F5) để chạy script.

## Bước 3: Cấu hình chuỗi kết nối

Mở file:

`CKFS_Management.WorkerService.VinhHNT\appsettings.json`

Sửa `ConnectionStrings` cho đúng với máy bạn:

- **Dùng Windows Authentication (đăng nhập Windows):**
```json
"DefaultConnection": "Data Source=.;Initial Catalog=CKFS_Managements;Integrated Security=True;TrustServerCertificate=True"
```
  Hoặc nếu SQL chạy named instance (ví dụ `SQLEXPRESS`):
```json
"DefaultConnection": "Data Source=.\\SQLEXPRESS;Initial Catalog=CKFS_Managements;Integrated Security=True;TrustServerCertificate=True"
```

- **Dùng SQL Server Authentication (user sa / mật khẩu):**
```json
"DefaultConnection": "Data Source=TÊN_MÁY\\TÊN_INSTANCE;Initial Catalog=CKFS_Managements;User ID=sa;Password=MẬT_KHẨU;TrustServerCertificate=True"
```
  Ví dụ: `Data Source=LAPTOP-EF9AH3K8\\VINH;Initial Catalog=CKFS_Managements;User ID=sa;Password=12345;TrustServerCertificate=True`

Lưu file sau khi sửa.

## Bước 4: Build solution

Mở **Terminal** (PowerShell hoặc CMD) tại thư mục gốc dự án (chứa file `.sln`), chạy:

```bash
cd e:\PRN222\SP26_PRN222_SE1811_ASM03_SE180198_VinhHNT

dotnet build SP26_PRN222_SE1811_ASM03_SE180198_VinhHNT.sln
```

Nếu thấy **Build succeeded** là đã build xong.

## Bước 5: Chạy ứng dụng (Worker)

Trong cùng thư mục dự án, chạy:

```bash
dotnet run --project CKFS_Management.WorkerService.VinhHNT
```

- Ứng dụng chạy nền, mỗi **5 giây** sẽ ghi dữ liệu recipes (JSON) ra file.
- File log nằm tại:  
  **`%LocalAppData%\CKFS_Management\DataLog_Recipes_VinhHNT.txt`**  
  (thường là `C:\Users\<TênBạn>\AppData\Local\CKFS_Management\DataLog_Recipes_VinhHNT.txt`)
- Để **dừng**: nhấn `Ctrl + C` trong cửa sổ terminal.

## Kiểm tra đã chạy đúng

1. Sau khi chạy vài chục giây, mở thư mục `%LocalAppData%\CKFS_Management\`.
2. Mở file `DataLog_Recipes_VinhHNT.txt` — mỗi dòng là một lần ghi (JSON danh sách recipes). Nếu database chưa có dữ liệu, có thể thấy `[]` hoặc vài dòng rỗng; khi đã có bản ghi trong `recipes_VinhHNT` thì sẽ thấy JSON đầy đủ.

---

## Tóm tắt nhanh

| Bước | Lệnh / Việc cần làm |
|------|----------------------|
| 1 | Cài .NET 8 SDK + SQL Server |
| 2 | Tạo database **CKFS_Managements**, chạy script **CKFS_Managements.sql** |
| 3 | Sửa `appsettings.json` → `ConnectionStrings:DefaultConnection` |
| 4 | `dotnet build SP26_PRN222_SE1811_ASM03_SE180198_VinhHNT.sln` |
| 5 | `dotnet run --project CKFS_Management.WorkerService.VinhHNT` |

---

## Build (tham khảo)

```bash
dotnet build SP26_PRN222_SE1811_ASM03_SE180198_VinhHNT.sln
```
