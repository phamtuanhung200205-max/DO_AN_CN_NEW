# 3H AUTO WMS — Hệ Thống Quản Lý Kho Thiết Bị & Phụ Tùng Ô Tô

> **Đồ án chuyên ngành** — Xây dựng hệ thống quản lý kho nội bộ (Warehouse Management System) cho doanh nghiệp thiết bị và phụ tùng ô tô **3H AUTO**, tích hợp phân quyền người dùng và trợ lý AI theo dõi, cảnh báo, tư vấn nhập/xuất kho theo thời gian thực.

---

## 1. Giới thiệu đề tài

Trong thực tế vận hành gara và kho phụ tùng ô tô, số lượng mã hàng (SKU / mã OEM) rất lớn, tương thích nhiều dòng xe và thường xuyên phát sinh nhập – xuất cho xưởng dịch vụ cũng như đại lý liên kết. Việc quản lý thủ công dễ gây thất thoát, nhầm vị trí kệ hoặc cạn hàng đột ngột.

**3H AUTO WMS** giải quyết bài toán trên bằng một ứng dụng web quản lý kho tập trung:
- Kiểm soát chính xác số lượng tồn kho, giá vốn và vị trí từng kệ (Khu A, B, C, D).
- Tự động cộng/trừ tồn kho an toàn bằng **Database Transaction** mỗi khi lập phiếu nhập/xuất (có kiểm tra chống xuất vượt tồn) và hỗ trợ in chứng từ kho.
- Cảnh báo tự động các vật tư chạm ngưỡng định mức tối thiểu (`MinQty`).
- Tích hợp **chức năng phụ Trợ lý AI** giúp chấm điểm sức khỏe kho, phát hiện vốn đọng, gợi ý số lượng nhập + nhà cung cấp phù hợp và hỏi – đáp trực tiếp trên dữ liệu kho.

---

## 2. Thông tin nhóm thực hiện & Phân chia công việc

| STT | Họ và Tên | MSSV | Lớp | Tỷ lệ | Phân công công việc cụ thể |
| :---: | :--- | :---: | :---: | :---: | :--- |
| 1 | **Nguyễn Chí Hải** | `2380600572` | `23DTHA5` | **50%** | • Thiết kế CSDL (`Models`, `AppDbContext`, EF Core Migrations, `DbInitializer`, script T-SQL).<br>• Xây dựng xác thực & phân quyền 2 vai trò `Admin` / `Staff` (`AuthController`, `AccessDenied`).<br>• Xây dựng phân hệ **Danh mục Vật tư & Tồn kho** (`InventoryController`: lọc, tìm kiếm, CRUD, upload ảnh, xuất CSV), **Sơ đồ Kệ** (`RacksController`) và **Quản trị CSDL** (`DatabaseController`).<br>• Quản lý repository GitHub và triển khai (Deploy) hệ thống Online. |
| 2 | **Phạm Tuấn Hùng** | `2380600780` | `23DTHA5` | **50%** | • Thiết kế giao diện tổng thể (`_Layout`, `SidebarViewComponent`, `TransactionModalViewComponent`, Tailwind CSS, responsive).<br>• Xây dựng phân hệ **Tổng quan kho** (`DashboardController`), **Phiếu Nhập / Xuất kho & In chứng từ** (`TransactionsController` + Database Transaction chống xuất vượt tồn).<br>• Xây dựng phân hệ **Cảnh báo định mức** (`AlertsController`) và **Quản lý Nhà cung cấp** (`SuppliersController` CRUD).<br>• Xây dựng chức năng phụ **Trợ lý AI theo dõi, cảnh báo & tư vấn nhập/xuất** (`AiAssistantController`, `AiWarehouseService`, bong bóng Chat AI nổi & tích hợp Google Gemini API). |

---

## 3. Sản phẩm chạy Online & Tài khoản thử nghiệm

- **Đường dẫn chạy Online (URL):** [https://threeh-auto-wms-q0i5.onrender.com](https://threeh-auto-wms-q0i5.onrender.com)
  *(Lưu ý: Hệ thống sử dụng gói Render Free nên nếu không có người truy cập trong 15 phút, lần mở đầu tiên có thể mất khoảng 30–50 giây để khởi động lại server).*
- **Dữ liệu mẫu:** Hệ thống tự động khởi tạo CSDL và nạp sẵn dữ liệu mẫu gồm **8 mã phụ tùng/thiết bị (SKU)**, **6 nhà cung cấp**, **4 phiếu nhập/xuất** và **2 tài khoản phân quyền** ngay lần chạy đầu tiên.

### Tài khoản đăng nhập thử nghiệm theo vai trò

| Vai trò | Tên đăng nhập | Mật khẩu | Phạm vi quyền hạn |
| :--- | :---: | :---: | :--- |
| **Quản trị viên (`Admin`)** | `admin` | `admin123` | **Toàn quyền:** Quản lý vật tư (Thêm/Sửa/Xóa), Nhập/Xuất kho, Quản lý Nhà cung cấp (CRUD), Quản trị CSDL (SQL Server / PostgreSQL) & chạy truy vấn SQL trực tiếp, Khôi phục dữ liệu mẫu, Cấu hình Google Gemini API. |
| **Nhân viên Thủ kho (`Staff`)** | `thukho` | `123456` | **Nghiệp vụ kho:** Xem Tổng quan, Tra cứu/Thêm/Sửa vật tư, Xuất CSV, Lập & In phiếu Nhập/Xuất, Xem Sơ đồ kệ, Cảnh báo, Tra cứu NCC, Chat Trợ lý AI. *(Không được Xóa vật tư, không chỉnh sửa NCC, không vào Quản trị CSDL, không được Khôi phục dữ liệu).* |

*(Trên màn hình đăng nhập có sẵn nút chọn nhanh 2 tài khoản mẫu để thuận tiện kiểm tra phân quyền).*

---

## 4. Công nghệ sử dụng

- **Backend:** ASP.NET Core MVC (.NET 10), C#, Entity Framework Core 10 (Code-First Migrations), Cookie Authentication & Role-Based Authorization (`[Authorize(Roles = "Admin")]`).
- **Frontend:** Razor Views, Tailwind CSS, Font Awesome 6, Vanilla JavaScript (Fetch API).
- **Cơ sở dữ liệu (Dual Provider):**
  - **Môi trường Local:** Microsoft SQL Server (`SQLEXPRESS` / `LocalDB`), hỗ trợ script T-SQL cho SSMS.
  - **Môi trường Online (Cloud):** PostgreSQL trên **Neon** (Singapore) tự động kích hoạt qua biến môi trường `DATABASE_URL` (`Npgsql.EntityFrameworkCore.PostgreSQL`).
- **Triển khai (Deploy):** Đóng gói bằng **Docker (Multi-stage Build)**, triển khai tự động (CI/CD) từ **GitHub** lên **Render** (khu vực Singapore, hỗ trợ HTTPS và Health Check `/health`).
- **Trợ lý AI (Hybrid):** 3H Auto Local AI Engine (truy vấn & phân tích CSDL trực tiếp không cần API Key) + tùy chọn kết nối **Google Gemini API** (`gemini-2.5-flash` / `gemini-2.5-pro`) cấu hình trực tiếp trên giao diện web hoặc qua biến môi trường.
- **Công cụ phát triển:** Visual Studio 2022/2026, SQL Server Management Studio (SSMS), Docker, Git / GitHub.

---

## 5. Các chức năng chính

1. **Xác thực & Phân quyền (`AuthController`):** Đăng nhập/Đăng xuất bảo mật bằng Cookie, phân quyền rõ ràng giữa `Admin` và `Staff`, trang thông báo từ chối truy cập `AccessDenied` (HTTP 403).
2. **Tổng quan kho (`DashboardController`):** Hiển thị 4 thẻ chỉ số KPI (Tổng SKU, Tổng giá trị tồn, Cảnh báo dưới định mức, Tổng phiếu Nhập/Xuất), tỷ trọng tồn kho theo 6 nhóm kỹ thuật, danh sách cần nhập gấp và nhật ký giao dịch gần nhất.
3. **Quản lý Danh mục Vật tư & Tồn kho (`InventoryController`):** Chuyển đổi chế độ xem **Bảng / Thẻ**, tìm kiếm theo mã SKU/OEM/dòng xe/vị trí kệ, lọc đa điều kiện, Thêm/Sửa/Xóa vật tư, upload ảnh sản phẩm (hoặc dán URL ảnh), xuất báo cáo tồn kho **CSV (UTF-8)**.
4. **Phiếu Nhập / Xuất kho (`TransactionsController`):** Lập phiếu Nhập/Xuất tự động cộng/trừ số lượng tồn trong Database Transaction, chặn xuất vượt tồn hiện tại, lọc theo loại phiếu và **xem/in chứng từ kho**.
5. **Sơ đồ Kệ & Khu vực kho (`RacksController`):** Trực quan hóa 4 khu lưu trữ (Khu A, B, C, D), mức độ lấp đầy theo sức chứa và danh sách vật tư trên từng kệ.
6. **Cảnh báo Định mức (`AlertsController`):** Liệt kê vật tư có `Tồn <= MinQty`, tự tính số lượng cần nhập đề xuất và nút lập phiếu nhập nhanh.
7. **Quản lý Nhà cung cấp (`SuppliersController`):** Danh bạ đối tác cung ứng OEM; `Admin` có toàn quyền Thêm/Sửa/Xóa, `Staff` tra cứu thông tin liên hệ.
8. **Quản trị CSDL (`DatabaseController` — Chỉ `Admin`):** Theo dõi trạng thái kết nối CSDL (SQL Server khi chạy Local / PostgreSQL khi chạy Online), thống kê số bản ghi các bảng, chạy câu lệnh SQL trực tiếp trên trình duyệt và tải file script `.sql`.
9. **Chức năng phụ — Trợ lý AI Nhập / Xuất (`AiAssistantController`):**
   - Chấm điểm **Sức khỏe kho (0–100)**, cảnh báo 3 cấp độ (`KHẨN CẤP` / `CẢNH BÁO` / `TỐI ƯU VỐN`).
   - Lập kế hoạch nhập hàng đề xuất (số lượng, dự trù ngân sách, gợi ý nhà cung cấp) kèm nút **+ Nhập AI** tự điền sẵn thông tin vào phiếu nhập.
   - Khung **Chat AI trực tiếp** trên trang `/AiAssistant` và **bong bóng Chat AI nổi** trên mọi trang nghiệp vụ; hỗ trợ nâng cấp sang **Google Gemini API**.

---

## 6. Cấu trúc mã nguồn

```text
DO_AN_CN_NEW/
├── Dockerfile                                   # Multi-stage Docker build (.NET 10 SDK → ASP.NET Core 10 Runtime)
├── render.yaml                                  # Cấu hình triển khai tự động trên Render (Singapore, /health)
├── README.md                                    # Tài liệu giới thiệu & hướng dẫn cài đặt
└── 3HAutoWMS/
    ├── 3HAutoWMS.sln                            # File Solution mở trực tiếp bằng Visual Studio
    └── ThreeHAutoWMS/
        ├── Controllers/                         # 9 Controllers phân tách theo nghiệp vụ
        │   ├── AuthController.cs
        │   ├── DashboardController.cs
        │   ├── InventoryController.cs
        │   ├── TransactionsController.cs
        │   ├── RacksController.cs
        │   ├── AlertsController.cs
        │   ├── SuppliersController.cs
        │   ├── DatabaseController.cs
        │   └── AiAssistantController.cs
        ├── Models/                              # 4 Entity Models (User, Supplier, InventoryItem, WarehouseTransaction)
        ├── Data/
        │   ├── AppDbContext.cs                  # EF Core DbContext & cấu hình khóa ngoại, index
        │   ├── DbInitializer.cs                 # Tự động Migrate/EnsureCreated & Seed dữ liệu mẫu
        │   └── database_3hauto_sqlserver.sql    # Script T-SQL đầy đủ để chạy trực tiếp trên SSMS
        ├── Migrations/                          # EF Core Code-First Migrations (InitialCreate)
        ├── Services/                            # Tầng xử lý nghiệp vụ & dịch vụ AI
        │   ├── IWarehouseService.cs / WarehouseService.cs
        │   └── IAiWarehouseService.cs / AiWarehouseService.cs
        ├── ViewComponents/                      # SidebarViewComponent & TransactionModalViewComponent
        ├── ViewModels/                          # Các lớp ViewModel cho từng màn hình
        ├── Views/                               # Razor Views chia theo từng Controller
        ├── wwwroot/                             # Tài nguyên tĩnh (CSS, JS, logo, video, uploads)
        ├── appsettings.json                     # Cấu hình chuỗi kết nối SQL Server & AI
        └── Program.cs                           # Điểm khởi chạy ứng dụng, Dual DB Provider & Middleware
```

---

## 7. Hướng dẫn cài đặt và chạy chương trình (Local)

### Yêu cầu môi trường
- **.NET 10 SDK** (hoặc Visual Studio 2022/2026 có workload *ASP.NET and web development*).
- **Microsoft SQL Server** (`.\SQLEXPRESS` hoặc `(localdb)\MSSQLLocalDB`) + **SSMS** (nếu muốn kiểm tra bảng dữ liệu trực quan).

### Bước 1: Clone mã nguồn từ GitHub
```bash
git clone https://github.com/phamtuanhung200205-max/DO_AN_CN_NEW.git
cd DO_AN_CN_NEW/3HAutoWMS
```

### Bước 2: Cấu hình chuỗi kết nối SQL Server
Mở file `ThreeHAutoWMS/appsettings.json`:
```json
"ConnectionStrings": {
  "DefaultConnection": "Server=.\\SQLEXPRESS;Database=3HAutoWMS;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True"
}
```
*(Nếu máy dùng LocalDB thay vì SQLEXPRESS, đổi `Server=.\\SQLEXPRESS` thành `Server=(localdb)\\MSSQLLocalDB`).*

### Bước 3: Chạy chương trình
- **Cách 1 — Bằng Visual Studio:**
  1. Mở file `3HAutoWMS.sln`.
  2. Nhấn **`F5`** (hoặc nút Run). Khi khởi chạy lần đầu, `DbInitializer` sẽ **tự động chạy Migration tạo database `3HAutoWMS` và nạp đầy đủ dữ liệu mẫu**.
- **Cách 2 — Bằng dòng lệnh (.NET CLI):**
  ```bash
  cd ThreeHAutoWMS
  dotnet restore
  dotnet ef database update
  dotnet run
  ```
- **Cách 3 — Khởi tạo CSDL thủ công bằng SSMS:**
  Mở file `ThreeHAutoWMS/Data/database_3hauto_sqlserver.sql` trên **SQL Server Management Studio** và nhấn **Execute (`F5`)**.

### Bước 4: (Tùy chọn) Bật chế độ Google Gemini AI
1. Lấy API Key miễn phí tại `https://aistudio.google.com/apikey`.
2. Đăng nhập bằng tài khoản `admin` → vào **Trợ lý AI Nhập / Xuất** → bấm **Cấu hình Google Gemini API** → dán key và bấm **Kiểm tra kết nối** → **Lưu Cấu Hình** *(hoặc thiết lập biến môi trường `AiSettings__GeminiApiKey` khi deploy trên Cloud)*.

---

## 8. Triển khai Online (Docker + Render + Neon PostgreSQL)

Hệ thống hỗ trợ triển khai tự động qua `Dockerfile` ở thư mục gốc:
- **Hosting Web:** Render Web Service (Runtime: `Docker`, Region: `Singapore`, Health Check: `/health`).
- **Database Cloud:** Neon Serverless PostgreSQL (Region: `Singapore`).
- **Biến môi trường trên Render:**
  - `ASPNETCORE_ENVIRONMENT=Production`
  - `DATABASE_URL=postgresql://...` *(chuỗi kết nối từ Neon — hệ thống tự nhận diện và khởi tạo bảng + dữ liệu mẫu)*
  - `AiSettings__GeminiApiKey=<tùy chọn>`
