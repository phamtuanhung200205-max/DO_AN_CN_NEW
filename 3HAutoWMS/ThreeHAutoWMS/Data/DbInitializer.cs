using Microsoft.EntityFrameworkCore;
using ThreeHAutoWMS.Models;

namespace ThreeHAutoWMS.Data;

public static class DbInitializer
{
    public static List<User> GetDefaultUsers() => new()
    {
        new User
        {
            Username = "admin",
            Password = "admin123",
            FullName = "Quản Trị Kho 3H AUTO",
            Role = "Admin",
            CreatedAt = new DateTime(2026, 11, 1, 8, 0, 0)
        },
        new User
        {
            Username = "thukho",
            Password = "123456",
            FullName = "Thủ Kho Minh Quân",
            Role = "Staff",
            CreatedAt = new DateTime(2026, 11, 2, 8, 0, 0)
        }
    };

    public static List<Supplier> GetDefaultSuppliers() => new()
    {
        new Supplier { Code = "NCC-KYB", Name = "KYB Vietnam Corp", ProductGroup = "Giảm Xóc & Hệ thống treo", Origin = "Nhật Bản", Phone = "028 3822 9911", Status = "Đối tác chiến lược" },
        new Supplier { Code = "NCC-AISIN", Name = "AISIN Seiki Co., Ltd", ProductGroup = "Bộ Côn Ly Hợp & Bơm nước", Origin = "Nhật Bản", Phone = "028 3910 4455", Status = "Đối tác chiến lược" },
        new Supplier { Code = "NCC-ADVICS", Name = "ADVICS Brake Systems", ProductGroup = "Hệ thống Phanh OEM", Origin = "Nhật Bản", Phone = "028 3775 1122", Status = "Đang cung ứng" },
        new Supplier { Code = "NCC-555", Name = "555 Sankei Industry", ProductGroup = "Phụ tùng Gầm, Rô-tuyn, Càng A", Origin = "Nhật Bản", Phone = "028 3855 6677", Status = "Đang cung ứng" },
        new Supplier { Code = "NCC-BOSCH", Name = "DENSO & BOSCH Automotive", ProductGroup = "Điện động cơ & Thiết bị chẩn đoán Gara", Origin = "Đức / Nhật Bản", Phone = "028 3620 8899", Status = "Đối tác chiến lược" },
        new Supplier { Code = "NCC-OEM", Name = "GMB & Toyota OEM Parts", ProductGroup = "Dầu nhớt, Nước làm mát & Bơm nước", Origin = "Nhật Bản / Thái Lan", Phone = "0912345678", Status = "Đang cung ứng" }
    };

    public static List<InventoryItem> GetDefaultInventory() => new()
    {
        new InventoryItem
        {
            Id = "SKU-001", Code = "333338-KYB",
            Name = "Phuộc nhún trước Toyota Vios 2014 - 2021 KYB Gas Shock",
            Category = "Giảm Xóc & Treo", Brand = "KYB (Nhật Bản)", CarModel = "Toyota Vios, Yaris",
            Zone = "Khu A", Location = "Kệ A1-02", Qty = 24, MinQty = 6, Unit = "Cái", CostPrice = 950000,
            Icon = "fa-arrows-up-down", Image = "", CreatedAt = new DateTime(2026, 11, 20, 8, 0, 0)
        },
        new InventoryItem
        {
            Id = "SKU-002", Code = "DTX-136",
            Name = "Bộ ly hợp mâm ép lá côn Toyota Innova 2.0 Aisin Chính Hãng",
            Category = "Bộ Côn Ly Hợp", Brand = "AISIN (Nhật Bản)", CarModel = "Toyota Innova 2.0",
            Zone = "Khu B", Location = "Kệ B1-05", Qty = 12, MinQty = 4, Unit = "Bộ", CostPrice = 2450000,
            Icon = "fa-ring", Image = "", CreatedAt = new DateTime(2026, 11, 20, 8, 5, 0)
        },
        new InventoryItem
        {
            Id = "SKU-003", Code = "SN856P",
            Name = "Bố thắng má phanh trước Mazda 3, Mazda 6, CX-5 Advics",
            Category = "Hệ thống Phanh", Brand = "ADVICS (Nhật Bản)", CarModel = "Mazda 3, Mazda 6, CX-5",
            Zone = "Khu B", Location = "Kệ B2-01", Qty = 4, MinQty = 8, Unit = "Bộ", CostPrice = 820000,
            Icon = "fa-shield-halved", Image = "", CreatedAt = new DateTime(2026, 11, 20, 8, 10, 0)
        },
        new InventoryItem
        {
            Id = "SKU-004", Code = "SB-3842",
            Name = "Rô-tuyn trụ dưới Honda City, Jazz chính hãng 555 Sankei",
            Category = "Phụ tùng Gầm", Brand = "555 THREE FIVE", CarModel = "Honda City, Jazz",
            Zone = "Khu A", Location = "Kệ A2-04", Qty = 18, MinQty = 6, Unit = "Cái", CostPrice = 480000,
            Icon = "fa-car-side", Image = "", CreatedAt = new DateTime(2026, 11, 20, 8, 15, 0)
        },
        new InventoryItem
        {
            Id = "SKU-005", Code = "27301-2B010",
            Name = "Mô-bin đánh lửa Hyundai Accent, Kia Rio Denso Chính Hãng",
            Category = "Động cơ & Điện", Brand = "DENSO", CarModel = "Hyundai Accent, Elantra, Kia Rio",
            Zone = "Khu C", Location = "Kệ C1-03", Qty = 3, MinQty = 5, Unit = "Cái", CostPrice = 680000,
            Icon = "fa-bolt", Image = "", CreatedAt = new DateTime(2026, 11, 20, 8, 20, 0)
        },
        new InventoryItem
        {
            Id = "SKU-006", Code = "BK3Q-8591-AD",
            Name = "Bơm nước làm mát động cơ Ford Ranger, Everest 2.2 / 3.2",
            Category = "Động cơ & Điện", Brand = "GMB", CarModel = "Ford Ranger, Everest, Transit",
            Zone = "Khu C", Location = "Kệ C2-02", Qty = 9, MinQty = 4, Unit = "Cái", CostPrice = 1150000,
            Icon = "fa-gears", Image = "", CreatedAt = new DateTime(2026, 11, 20, 8, 25, 0)
        },
        new InventoryItem
        {
            Id = "SKU-007", Code = "EQ-OBD3H-PRO",
            Name = "Máy chẩn đoán lỗi đa năng & Thiết bị đo áp suất buồng đốt Gara",
            Category = "Thiết bị Gara & Dầu nhớt", Brand = "BOSCH GARAGE", CarModel = "Đa dòng xe OBD-II",
            Zone = "Khu D", Location = "Tủ D1-01", Qty = 5, MinQty = 2, Unit = "Bộ", CostPrice = 6500000,
            Icon = "fa-screwdriver-wrench", Image = "", CreatedAt = new DateTime(2026, 11, 20, 8, 30, 0)
        },
        new InventoryItem
        {
            Id = "SKU-008", Code = "08886-02305",
            Name = "Dầu hộp số tự động ATF WS Toyota / Lexus 4 Lít",
            Category = "Thiết bị Gara & Dầu nhớt", Brand = "TOYOTA OEM", CarModel = "Camry, Fortuner, Corolla Cross",
            Zone = "Khu D", Location = "Kệ D2-06", Qty = 0, MinQty = 10, Unit = "Bình", CostPrice = 1080000,
            Icon = "fa-oil-can", Image = "", CreatedAt = new DateTime(2026, 11, 20, 8, 35, 0)
        }
    };

    public static List<WarehouseTransaction> GetDefaultTransactions() => new()
    {
        new WarehouseTransaction
        {
            Id = "PN-261101", Type = "IN", ProductId = "SKU-001", ProductCode = "333338-KYB",
            ProductName = "Phuộc nhún trước Toyota Vios 2014 - 2021 KYB Gas Shock",
            Qty = 12, Unit = "Cái", Partner = "Nhà phân phối KYB Việt Nam",
            Note = "Nhập lô hàng định kỳ tháng 11", Operator = "Thủ kho Minh Quân",
            Time = "28/11/2026 08:30", CreatedAt = new DateTime(2026, 11, 28, 8, 30, 0)
        },
        new WarehouseTransaction
        {
            Id = "PX-261102", Type = "OUT", ProductId = "SKU-003", ProductCode = "SN856P",
            ProductName = "Bố thắng má phanh trước Mazda 3, Mazda 6, CX-5 Advics",
            Qty = 4, Unit = "Bộ", Partner = "Xưởng Dịch Vụ Gara 3H - Khu Sửa Chữa B",
            Note = "Xuất lắp bảo dưỡng xe khách Mazda CX-5", Operator = "Kỹ thuật viên Hoàng Nam",
            Time = "28/11/2026 10:15", CreatedAt = new DateTime(2026, 11, 28, 10, 15, 0)
        },
        new WarehouseTransaction
        {
            Id = "PX-261103", Type = "OUT", ProductId = "SKU-008", ProductCode = "08886-02305",
            ProductName = "Dầu hộp số tự động ATF WS Toyota / Lexus 4 Lít",
            Qty = 6, Unit = "Bình", Partner = "Đại lý Gara Liên Kết Quận 7",
            Note = "Xuất đơn sỉ mã ĐH-904", Operator = "Thủ kho Minh Quân",
            Time = "28/11/2026 14:20", CreatedAt = new DateTime(2026, 11, 28, 14, 20, 0)
        },
        new WarehouseTransaction
        {
            Id = "PN-261104", Type = "IN", ProductId = "SKU-002", ProductCode = "DTX-136",
            ProductName = "Bộ ly hợp mâm ép lá côn Toyota Innova 2.0 Aisin Chính Hãng",
            Qty = 6, Unit = "Bộ", Partner = "Công ty Phụ Tùng Aisin Đông Nam Á",
            Note = "Bổ sung tồn kho an toàn", Operator = "Thủ kho Minh Quân",
            Time = "28/11/2026 15:45", CreatedAt = new DateTime(2026, 11, 28, 15, 45, 0)
        }
    };

    public static async Task InitializeAsync(AppDbContext context)
    {
        if (context.Database.IsNpgsql())
        {
            await context.Database.EnsureCreatedAsync();
        }
        else
        {
            await context.Database.MigrateAsync();
        }

        // Đảm bảo tài khoản admin chuẩn hóa Role = "Admin" và có thêm tài khoản thử nghiệm vai trò Staff ("thukho")
        var adminUser = await context.Users.FirstOrDefaultAsync(u => u.Username == "admin");
        if (adminUser == null)
        {
            context.Users.Add(GetDefaultUsers()[0]);
        }
        else if (adminUser.Role != "Admin")
        {
            adminUser.Role = "Admin";
        }

        if (!await context.Users.AnyAsync(u => u.Username == "thukho"))
        {
            context.Users.Add(GetDefaultUsers()[1]);
        }
        await context.SaveChangesAsync();

        if (!await context.Suppliers.AnyAsync())
        {
            context.Suppliers.AddRange(GetDefaultSuppliers());
            await context.SaveChangesAsync();
        }

        if (!await context.InventoryItems.AnyAsync())
        {
            context.InventoryItems.AddRange(GetDefaultInventory());
            await context.SaveChangesAsync();
        }

        if (!await context.Transactions.AnyAsync())
        {
            context.Transactions.AddRange(GetDefaultTransactions());
            await context.SaveChangesAsync();
        }
    }
}

