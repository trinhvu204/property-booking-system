Property Booking System

Ứng dụng web ASP.NET Core MVC hỗ trợ đăng tin và quản lý bất động sản. Giao diện được render bằng Razor, dữ liệu lưu trong SQL Server thông qua Entity Framework Core, còn ASP.NET Core Identity xử lý tài khoản và phân quyền.

1. Chức năng chính

- Xem danh sách bất động sản, tìm theo tên và lọc theo danh mục.
- Xem chi tiết tin, bao gồm giá, địa chỉ, mô tả, hình ảnh và vị trí trên bản đồ.
- Đăng tin với nhiều hình ảnh; vị trí có thể được tìm từ địa chỉ.
- Quản trị viên chỉnh sửa, xóa, duyệt hoặc hủy duyệt tin.
- Quản lý danh mục và tài khoản người dùng.
- Đăng nhập/đăng ký bằng tài khoản ứng dụng; dự án cũng cấu hình đăng nhập Google.

Tin chưa được duyệt bị ẩn khỏi danh sách đối với người không phải quản trị viên. Các quy tắc quyền cụ thể nằm tại các controller tương ứng.

2. Công nghệ và kiến trúc

- Backend: C#, .NET 8, ASP.NET Core MVC, Razor Pages và ASP.NET Core Identity.
- Frontend: Razor Views/Pages, HTML, CSS, JavaScript và Bootstrap.
- Bản đồ: Leaflet và OpenStreetMap; trang tạo tin gọi Nominatim để tìm tọa độ từ địa chỉ.
- Database: SQL Server, truy cập qua Entity Framework Core.

Luồng chính:

Trình duyệt → MVC Controller → Repository → ApplicationDbContext/EF Core → SQL Server
                         ↘ Razor View → HTML trả về trình duyệt

Identity dùng chung ApplicationDbContext với dữ liệu nghiệp vụ. Các repository được đăng ký bằng dependency injection trong Program.cs.

3. Cấu trúc source

DAWeb_DBS/
├── Areas/Identity/Pages/  # Trang đăng nhập, đăng ký và quản lý tài khoản Identity
├── Controllers/          # Xử lý request MVC
├── Migrations/            # Lịch sử schema EF Core và model snapshot
├── Models/                # Entity, DbContext và khởi tạo role/tài khoản
├── Repositories/          # Interface và triển khai truy cập dữ liệu
├── Views/                 # Razor Views và layout dùng chung
└── wwwroot/               # CSS, JavaScript, thư viện và ảnh tĩnh/tải lên


4. Mô hình dữ liệu

- Property: thông tin tin đăng, giá, trạng thái, ảnh chính, tọa độ và trạng thái duyệt.
- Category: danh mục của tin đăng; một danh mục có thể chứa nhiều bất động sản.
- Images: ảnh bổ sung, liên kết với một bất động sản.
- ApplicationUser: tài khoản Identity mở rộng với họ tên và số điện thoại.

5. Chạy dự án

- .NET 8 SDK.
- SQL Server có thể truy cập từ máy chạy ứng dụng.
- EF Core CLI (dotnet-ef) để áp dụng migrations.

 6. Tác giả

 Trinh Ngoc Vu and Tran Thi Kim Nghi
 Sinh viên / Backend Developer

---



