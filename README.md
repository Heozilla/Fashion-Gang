# FashionGang — Website Bán Hàng Thời Trang Nam

Website thương mại điện tử chuyên đồ thời trang nam hiện đại, được xây dựng bằng **C# ASP.NET Core Web API** + **React (Vite)** + **SQL Server**.

---

## 🛠️ Công nghệ sử dụng

| Thành phần | Công nghệ |
| :--- | :--- |
| **Frontend** | React (Vite) + React Router + Custom CSS (Montserrat Font) |
| **Backend** | C# ASP.NET Core Web API (.NET 9.0) |
| **Database** | SQL Server (CSDL: `FashionGang`) |
| **ORM** | Entity Framework Core (EF Core) |

---

## 💻 Yêu cầu cài đặt

Trước khi chạy dự án, máy của bạn cần cài đặt sẵn:
- **.NET 9.0 SDK**
- **Node.js** (Phiên bản v18 trở lên)
- **SQL Server & SQL Server Management Studio (SSMS)**
- **Git**

---

## 🚀 Hướng dẫn khởi chạy dự án

### 1. Cấu hình Database
1. Mở SQL Server Management Studio (SSMS), tạo cơ sở dữ liệu có tên là `FashionGang`.
2. Chạy tệp script [DB.sql](file:///c:/Users/admin/Fashion-Gang/DB.sql) ở thư mục gốc để khởi tạo toàn bộ cấu trúc bảng và nạp dữ liệu mẫu.

### 2. Khởi động Backend (C# Web API)
1. Di chuyển vào thư mục dự án API:
   ```bash
   cd backend/FashionGang.API
   ```
2. Đảm bảo chuỗi kết nối trong tệp `appsettings.json` đã đúng với cấu hình máy của bạn (mặc định đã cấu hình server `MSI` và database `FashionGang`).
3. Chạy dự án:
   ```bash
   dotnet run
   ```
   *Backend mặc định sẽ chạy và lắng nghe các yêu cầu API tại địa chỉ local port được in trên terminal.*

### 3. Khởi động Frontend (React + Vite)
1. Mở một terminal mới và di chuyển vào thư mục frontend:
   ```bash
   cd frontend
   ```
2. Cài đặt các thư viện phụ thuộc (nếu chạy lần đầu):
   ```bash
   npm install
   ```
3. Khởi động server phát triển:
   ```bash
   npm run dev
   ```
   *Mở trình duyệt và truy cập `http://localhost:5173` để xem giao diện cửa hàng.*
