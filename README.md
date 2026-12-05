<div align="center">

# SchoolAppCoreRazor

**Ứng dụng web quản lý dữ liệu trường học được xây dựng bằng ASP.NET Core Razor Pages và Entity Framework Core.**

[![.NET](https://img.shields.io/badge/.NET-10.0-512BD4?logo=dotnet&logoColor=white)](https://dotnet.microsoft.com/)
[![ASP.NET Core](https://img.shields.io/badge/ASP.NET%20Core-Razor%20Pages-512BD4?logo=dotnet&logoColor=white)](https://learn.microsoft.com/aspnet/core/razor-pages/)
[![Database](https://img.shields.io/badge/Database-SQL%20Server-CC2927?logo=microsoftsqlserver&logoColor=white)](https://www.microsoft.com/sql-server)

</div>

---

## Giới thiệu

`SchoolAppCoreRazor` là dự án quản lý thông tin trường học với giao diện Razor Pages. Ứng dụng sử dụng Entity Framework Core để làm việc với SQL Server và tổ chức dữ liệu quanh các đối tượng như sinh viên, giảng viên, khóa học, khoa và đăng ký học.

## Tính năng

- Các trang quản lý sinh viên, giảng viên, khóa học, khoa và đăng ký học.
- Kết nối SQL Server thông qua Entity Framework Core.
- Giao diện được xây dựng bằng ASP.NET Core Razor Pages.
- Tự tạo cơ sở dữ liệu khi ứng dụng khởi chạy lần đầu nếu cơ sở dữ liệu chưa tồn tại.

## Công nghệ

- C# và ASP.NET Core Razor Pages
- .NET 10
- Entity Framework Core 10
- SQL Server
- HTML, CSS và JavaScript

## Bắt đầu

### Yêu cầu

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- SQL Server hoặc SQL Server LocalDB

### Cài đặt và chạy

```bash
git clone https://github.com/PhamMinh-777/Lab8_SE_524K0023.git
cd Lab8_SE_524K0023
dotnet restore
dotnet run
```

Mở địa chỉ được hiển thị trong terminal (thường là `https://localhost:xxxx`) bằng trình duyệt.

### Cấu hình cơ sở dữ liệu

Chuỗi kết nối `SchoolDBConnectionString` được khai báo trong `appsettings.json`. Cấu hình hiện tại dùng SQL Server LocalDB:

```json
{
  "ConnectionStrings": {
    "SchoolDBConnectionString": "Server=(localdb)\\MSSQLLocalDB;Database=SchoolDB;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True"
  }
}
```

Nếu dùng SQL Server khác, hãy thay giá trị chuỗi kết nối cho phù hợp. Không đưa thông tin xác thực hoặc bí mật môi trường triển khai vào Git; hãy dùng User Secrets hoặc biến môi trường.

> Ứng dụng gọi `EnsureCreatedAsync()` khi khởi động để tạo cơ sở dữ liệu nếu chưa có. Với dự án cần quản lý thay đổi schema lâu dài, hãy cân nhắc dùng Entity Framework Core migrations.

## Cấu trúc dự án

```text
.
├── Models/          # Các model và SchoolContext
├── Pages/           # Razor Pages cho các chức năng của ứng dụng
│   ├── Courses/
│   ├── Departments/
│   ├── Enrollments/
│   ├── Instructors/
│   └── Students/
├── wwwroot/         # Tài nguyên tĩnh
├── Program.cs       # Đăng ký dịch vụ và cấu hình ứng dụng
└── appsettings.json # Cấu hình ứng dụng và chuỗi kết nối
```

## Đóng góp

Bạn có thể tạo issue để báo lỗi hoặc đề xuất tính năng. Khi gửi pull request, vui lòng mô tả thay đổi và cách kiểm tra.

## Giấy phép

Kho lưu trữ hiện chưa nêu giấy phép. Hãy bổ sung tệp `LICENSE` nếu dự án được phát hành theo một giấy phép cụ thể.
