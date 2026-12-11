-- =====================================================================
-- 3H AUTO WMS - SQL SERVER DATABASE SCRIPT (T-SQL)
-- Có thể chạy trực tiếp trên SQL Server Management Studio (SSMS)
-- =====================================================================

IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = N'3HAutoWMS')
BEGIN
    CREATE DATABASE [3HAutoWMS];
END
GO

USE [3HAutoWMS];
GO

IF OBJECT_ID(N'dbo.Users', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Users (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        Username NVARCHAR(50) NOT NULL UNIQUE,
        Password NVARCHAR(100) NOT NULL,
        FullName NVARCHAR(150) NOT NULL,
        Role NVARCHAR(100) NOT NULL DEFAULT N'Thủ kho / Admin',
        CreatedAt DATETIME2 NOT NULL DEFAULT GETDATE()
    );
END
GO

IF OBJECT_ID(N'dbo.Suppliers', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Suppliers (
        Code NVARCHAR(50) PRIMARY KEY,
        Name NVARCHAR(200) NOT NULL,
        ProductGroup NVARCHAR(200) NOT NULL,
        Origin NVARCHAR(100) NOT NULL,
        Phone NVARCHAR(50) NOT NULL,
        Status NVARCHAR(100) NOT NULL DEFAULT N'Đang cung ứng'
    );
END
GO

IF OBJECT_ID(N'dbo.Inventory', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Inventory (
        Id NVARCHAR(50) PRIMARY KEY,
        Code NVARCHAR(100) NOT NULL,
        Name NVARCHAR(300) NOT NULL,
        Category NVARCHAR(100) NOT NULL,
        Brand NVARCHAR(100) NOT NULL,
        CarModel NVARCHAR(200) NULL,
        Zone NVARCHAR(50) NOT NULL,
        Location NVARCHAR(50) NOT NULL,
        Qty INT NOT NULL DEFAULT 0,
        MinQty INT NOT NULL DEFAULT 5,
        Unit NVARCHAR(50) NOT NULL DEFAULT N'Cái',
        CostPrice DECIMAL(18,0) NOT NULL DEFAULT 0,
        Icon NVARCHAR(100) NOT NULL DEFAULT N'fa-gears',
        Image NVARCHAR(1000) NULL,
        CreatedAt DATETIME2 NOT NULL DEFAULT GETDATE()
    );
END
GO

IF OBJECT_ID(N'dbo.Transactions', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Transactions (
        Id NVARCHAR(50) PRIMARY KEY,
        Type NVARCHAR(10) NOT NULL CHECK (Type IN ('IN', 'OUT')),
        ProductId NVARCHAR(50) NOT NULL,
        ProductCode NVARCHAR(100) NOT NULL,
        ProductName NVARCHAR(300) NOT NULL,
        Qty INT NOT NULL,
        Unit NVARCHAR(50) NOT NULL,
        Partner NVARCHAR(250) NOT NULL,
        Note NVARCHAR(500) NULL,
        Operator NVARCHAR(150) NOT NULL,
        Time NVARCHAR(50) NOT NULL,
        CreatedAt DATETIME2 NOT NULL DEFAULT GETDATE(),
        CONSTRAINT FK_Transactions_Inventory FOREIGN KEY (ProductId)
            REFERENCES dbo.Inventory(Id) ON DELETE CASCADE
    );
END
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Users WHERE Username = N'admin')
BEGIN
    INSERT INTO dbo.Users (Username, Password, FullName, Role)
    VALUES (N'admin', N'admin123', N'Quản Trị Kho 3H AUTO', N'Admin');
END
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Users WHERE Username = N'thukho')
BEGIN
    INSERT INTO dbo.Users (Username, Password, FullName, Role)
    VALUES (N'thukho', N'123456', N'Thủ Kho Minh Quân', N'Staff');
END
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Suppliers)
BEGIN
    INSERT INTO dbo.Suppliers (Code, Name, ProductGroup, Origin, Phone, Status) VALUES
    (N'NCC-KYB', N'KYB Vietnam Corp', N'Giảm Xóc & Hệ thống treo', N'Nhật Bản', N'028 3822 9911', N'Đối tác chiến lược'),
    (N'NCC-AISIN', N'AISIN Seiki Co., Ltd', N'Bộ Côn Ly Hợp & Bơm nước', N'Nhật Bản', N'028 3910 4455', N'Đối tác chiến lược'),
    (N'NCC-ADVICS', N'ADVICS Brake Systems', N'Hệ thống Phanh OEM', N'Nhật Bản', N'028 3775 1122', N'Đang cung ứng'),
    (N'NCC-555', N'555 Sankei Industry', N'Phụ tùng Gầm, Rô-tuyn, Càng A', N'Nhật Bản', N'028 3855 6677', N'Đang cung ứng'),
    (N'NCC-BOSCH', N'DENSO & BOSCH Automotive', N'Điện động cơ & Thiết bị chẩn đoán Gara', N'Đức / Nhật Bản', N'028 3620 8899', N'Đối tác chiến lược'),
    (N'NCC-OEM', N'GMB & Toyota OEM Parts', N'Dầu nhớt, Nước làm mát & Bơm nước', N'Nhật Bản / Thái Lan', N'0912345678', N'Đang cung ứng');
END
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Inventory)
BEGIN
    INSERT INTO dbo.Inventory (Id, Code, Name, Category, Brand, CarModel, Zone, Location, Qty, MinQty, Unit, CostPrice, Icon, Image) VALUES
    (N'SKU-001', N'333338-KYB', N'Phuộc nhún trước Toyota Vios 2014 - 2021 KYB Gas Shock', N'Giảm Xóc & Treo', N'KYB (Nhật Bản)', N'Toyota Vios, Yaris', N'Khu A', N'Kệ A1-02', 24, 6, N'Cái', 950000, N'fa-arrows-up-down', N''),
    (N'SKU-002', N'DTX-136', N'Bộ ly hợp mâm ép lá côn Toyota Innova 2.0 Aisin Chính Hãng', N'Bộ Côn Ly Hợp', N'AISIN (Nhật Bản)', N'Toyota Innova 2.0', N'Khu B', N'Kệ B1-05', 12, 4, N'Bộ', 2450000, N'fa-ring', N''),
    (N'SKU-003', N'SN856P', N'Bố thắng má phanh trước Mazda 3, Mazda 6, CX-5 Advics', N'Hệ thống Phanh', N'ADVICS (Nhật Bản)', N'Mazda 3, Mazda 6, CX-5', N'Khu B', N'Kệ B2-01', 4, 8, N'Bộ', 820000, N'fa-shield-halved', N''),
    (N'SKU-004', N'SB-3842', N'Rô-tuyn trụ dưới Honda City, Jazz chính hãng 555 Sankei', N'Phụ tùng Gầm', N'555 THREE FIVE', N'Honda City, Jazz', N'Khu A', N'Kệ A2-04', 18, 6, N'Cái', 480000, N'fa-car-side', N''),
    (N'SKU-005', N'27301-2B010', N'Mô-bin đánh lửa Hyundai Accent, Kia Rio Denso Chính Hãng', N'Động cơ & Điện', N'DENSO', N'Hyundai Accent, Elantra, Kia Rio', N'Khu C', N'Kệ C1-03', 3, 5, N'Cái', 680000, N'fa-bolt', N''),
    (N'SKU-006', N'BK3Q-8591-AD', N'Bơm nước làm mát động cơ Ford Ranger, Everest 2.2 / 3.2', N'Động cơ & Điện', N'GMB', N'Ford Ranger, Everest, Transit', N'Khu C', N'Kệ C2-02', 9, 4, N'Cái', 1150000, N'fa-gears', N''),
    (N'SKU-007', N'EQ-OBD3H-PRO', N'Máy chẩn đoán lỗi đa năng & Thiết bị đo áp suất buồng đốt Gara', N'Thiết bị Gara & Dầu nhớt', N'BOSCH GARAGE', N'Đa dòng xe OBD-II', N'Khu D', N'Tủ D1-01', 5, 2, N'Bộ', 6500000, N'fa-screwdriver-wrench', N''),
    (N'SKU-008', N'08886-02305', N'Dầu hộp số tự động ATF WS Toyota / Lexus 4 Lít', N'Thiết bị Gara & Dầu nhớt', N'TOYOTA OEM', N'Camry, Fortuner, Corolla Cross', N'Khu D', N'Kệ D2-06', 0, 10, N'Bình', 1080000, N'fa-oil-can', N'');
END
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Transactions)
BEGIN
    INSERT INTO dbo.Transactions (Id, Type, ProductId, ProductCode, ProductName, Qty, Unit, Partner, Note, Operator, Time) VALUES
    (N'PN-261101', N'IN', N'SKU-001', N'333338-KYB', N'Phuộc nhún trước Toyota Vios 2014 - 2021 KYB Gas Shock', 12, N'Cái', N'Nhà phân phối KYB Việt Nam', N'Nhập lô hàng định kỳ tháng 11', N'Thủ kho Minh Quân', N'28/11/2026 08:30'),
    (N'PX-261102', N'OUT', N'SKU-003', N'SN856P', N'Bố thắng má phanh trước Mazda 3, Mazda 6, CX-5 Advics', 4, N'Bộ', N'Xưởng Dịch Vụ Gara 3H - Khu Sửa Chữa B', N'Xuất lắp bảo dưỡng xe khách Mazda CX-5', N'Kỹ thuật viên Hoàng Nam', N'28/11/2026 10:15'),
    (N'PX-261103', N'OUT', N'SKU-008', N'08886-02305', N'Dầu hộp số tự động ATF WS Toyota / Lexus 4 Lít', 6, N'Bình', N'Đại lý Gara Liên Kết Quận 7', N'Xuất đơn sỉ mã ĐH-904', N'Thủ kho Minh Quân', N'28/11/2026 14:20'),
    (N'PN-261104', N'IN', N'SKU-002', N'DTX-136', N'Bộ ly hợp mâm ép lá côn Toyota Innova 2.0 Aisin Chính Hãng', 6, N'Bộ', N'Công ty Phụ Tùng Aisin Đông Nam Á', N'Bổ sung tồn kho an toàn', N'Thủ kho Minh Quân', N'28/11/2026 15:45');
END
GO

