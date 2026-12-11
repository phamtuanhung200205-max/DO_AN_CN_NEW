using System.Text;
using Microsoft.EntityFrameworkCore;
using ThreeHAutoWMS.Data;
using ThreeHAutoWMS.Models;
using ThreeHAutoWMS.ViewModels;

namespace ThreeHAutoWMS.Services;

public class WarehouseService : IWarehouseService
{
    private readonly AppDbContext _db;

    private static readonly (string Name, string Icon, string Color)[] CategoriesMeta =
    {
        ("Phụ tùng Gầm", "fa-car-side", "bg-brand-primary"),
        ("Giảm Xóc & Treo", "fa-arrows-up-down", "bg-sky-500"),
        ("Hệ thống Phanh", "fa-shield-halved", "bg-indigo-500"),
        ("Bộ Côn Ly Hợp", "fa-ring", "bg-emerald-500"),
        ("Động cơ & Điện", "fa-gears", "bg-amber-500"),
        ("Thiết bị Gara & Dầu nhớt", "fa-screwdriver-wrench", "bg-purple-500")
    };

    private static readonly (string Id, string Title, string Desc, int Capacity, string Icon)[] ZonesMeta =
    {
        ("Khu A", "Khu A — Phụ Tùng Gầm & Hệ Thống Treo", "Lưu trữ Phuộc nhún KYB, Rô-tuyn 555, Càng A, Cao su gầm", 250, "fa-car-on"),
        ("Khu B", "Khu B — Hệ Thống Phanh & Bộ Côn Ly Hợp", "Lưu trữ Má phanh Advics, Đĩa phanh, Mâm ép & Lá côn Aisin", 200, "fa-compact-disc"),
        ("Khu C", "Khu C — Phụ Tùng Động Cơ & Hệ Thống Điện", "Lưu trữ Bơm nước, Mô-bin đánh lửa Denso, Bugi, Dây Curoa", 180, "fa-gears"),
        ("Khu D", "Khu D — Thiết Bị Chẩn Đoán Gara & Hóa Chất", "Lưu trữ Máy đọc lỗi OBD, Dụng cụ sửa chữa, Dầu nhớt & Nước làm mát", 150, "fa-screwdriver-wrench")
    };

    public WarehouseService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<DashboardViewModel> GetDashboardAsync()
    {
        var items = await _db.InventoryItems.AsNoTracking().OrderByDescending(i => i.CreatedAt).ToListAsync();
        var transactions = await _db.Transactions.AsNoTracking().OrderByDescending(t => t.CreatedAt).ToListAsync();

        var totalUnits = items.Sum(i => i.Qty);
        var totalUnitsSafe = Math.Max(1, totalUnits);

        var breakdown = CategoriesMeta.Select(c =>
        {
            var catItems = items.Where(i => i.Category == c.Name).ToList();
            var units = catItems.Sum(i => i.Qty);
            var val = catItems.Sum(i => i.TotalValue);
            var pct = Math.Min(100, (int)Math.Round((double)units / totalUnitsSafe * 100));
            return new CategoryBreakdownItem
            {
                Name = c.Name,
                Icon = c.Icon,
                ColorClass = c.Color,
                SkuCount = catItems.Count,
                TotalUnits = units,
                TotalValue = val,
                Percentage = pct
            };
        }).ToList();

        return new DashboardViewModel
        {
            TotalSku = items.Count,
            TotalUnits = totalUnits,
            TotalValue = items.Sum(i => i.TotalValue),
            LowStockCount = items.Count(i => i.Qty <= i.MinQty),
            OutOfStockCount = items.Count(i => i.Qty <= 0),
            TransactionCount = transactions.Count,
            InTransactionCount = transactions.Count(t => t.Type == "IN"),
            OutTransactionCount = transactions.Count(t => t.Type == "OUT"),
            CategoryBreakdown = breakdown,
            LowStockItems = items.Where(i => i.Qty <= i.MinQty).ToList(),
            RecentTransactions = transactions.Take(5).ToList()
        };
    }

    public async Task<List<InventoryItem>> GetFilteredInventoryAsync(string? category, string? status, string? zone, string? search)
    {
        var query = _db.InventoryItems.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(category) && category != "all")
        {
            query = query.Where(i => i.Category == category);
        }

        if (!string.IsNullOrWhiteSpace(zone) && zone != "all")
        {
            query = query.Where(i => i.Zone == zone);
        }

        if (!string.IsNullOrWhiteSpace(status) && status != "all")
        {
            query = status switch
            {
                "out" => query.Where(i => i.Qty <= 0),
                "low" => query.Where(i => i.Qty > 0 && i.Qty <= i.MinQty),
                "ok" => query.Where(i => i.Qty > i.MinQty),
                _ => query
            };
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            var q = search.Trim().ToLower();
            query = query.Where(i =>
                i.Name.ToLower().Contains(q) ||
                i.Code.ToLower().Contains(q) ||
                i.Id.ToLower().Contains(q) ||
                i.Brand.ToLower().Contains(q) ||
                (i.CarModel != null && i.CarModel.ToLower().Contains(q)) ||
                i.Location.ToLower().Contains(q));
        }

        return await query.OrderByDescending(i => i.CreatedAt).ThenBy(i => i.Id).ToListAsync();
    }

    public async Task<InventoryItem?> GetInventoryByIdAsync(string id)
    {
        return await _db.InventoryItems.FirstOrDefaultAsync(i => i.Id == id);
    }

    public async Task<List<InventoryItem>> GetAllInventoryAsync()
    {
        return await _db.InventoryItems.AsNoTracking().OrderBy(i => i.Id).ToListAsync();
    }

    public async Task<InventoryItem> SaveInventoryItemAsync(InventoryFormViewModel model, string webRootPath)
    {
        string? finalImage = model.ExistingImage ?? string.Empty;

        if (model.ClearImage)
        {
            finalImage = string.Empty;
        }

        if (model.ImageFile != null && model.ImageFile.Length > 0)
        {
            var ext = Path.GetExtension(model.ImageFile.FileName).ToLowerInvariant();
            var allowed = new[] { ".jpg", ".jpeg", ".png", ".webp", ".gif" };
            if (allowed.Contains(ext))
            {
                var uploadsDir = Path.Combine(webRootPath, "uploads", "products");
                Directory.CreateDirectory(uploadsDir);
                var fileName = $"prod_{DateTime.Now:yyyyMMddHHmmss}_{Guid.NewGuid():N}{ext}";
                var filePath = Path.Combine(uploadsDir, fileName);
                await using var stream = new FileStream(filePath, FileMode.Create);
                await model.ImageFile.CopyToAsync(stream);
                finalImage = $"/uploads/products/{fileName}";
            }
        }
        else if (!string.IsNullOrWhiteSpace(model.ImageUrl))
        {
            finalImage = model.ImageUrl.Trim();
        }

        InventoryItem? entity = null;
        if (!string.IsNullOrWhiteSpace(model.Id))
        {
            entity = await _db.InventoryItems.FirstOrDefaultAsync(i => i.Id == model.Id);
        }

        if (entity != null)
        {
            entity.Name = model.Name.Trim();
            entity.Code = model.Code.Trim().ToUpperInvariant();
            entity.Category = model.Category;
            entity.Brand = model.Brand.Trim();
            entity.CarModel = string.IsNullOrWhiteSpace(model.CarModel) ? "Đa dòng xe" : model.CarModel.Trim();
            entity.Zone = model.Zone;
            entity.Location = model.Location.Trim();
            entity.Qty = model.Qty;
            entity.MinQty = model.MinQty;
            entity.Unit = model.Unit;
            entity.CostPrice = model.CostPrice;
            entity.Icon = string.IsNullOrWhiteSpace(model.Icon) ? "fa-gears" : model.Icon;
            entity.Image = finalImage;
        }
        else
        {
            var existingIds = await _db.InventoryItems.Select(i => i.Id).ToListAsync();
            var nextNum = 1;
            foreach (var eid in existingIds)
            {
                if (eid.StartsWith("SKU-", StringComparison.OrdinalIgnoreCase) &&
                    int.TryParse(eid[4..], out var parsed) && parsed >= nextNum)
                {
                    nextNum = parsed + 1;
                }
            }

            entity = new InventoryItem
            {
                Id = $"SKU-{nextNum:D3}",
                Name = model.Name.Trim(),
                Code = model.Code.Trim().ToUpperInvariant(),
                Category = model.Category,
                Brand = model.Brand.Trim(),
                CarModel = string.IsNullOrWhiteSpace(model.CarModel) ? "Đa dòng xe" : model.CarModel.Trim(),
                Zone = model.Zone,
                Location = model.Location.Trim(),
                Qty = model.Qty,
                MinQty = model.MinQty,
                Unit = model.Unit,
                CostPrice = model.CostPrice,
                Icon = string.IsNullOrWhiteSpace(model.Icon) ? "fa-gears" : model.Icon,
                Image = finalImage,
                CreatedAt = DateTime.Now
            };
            _db.InventoryItems.Add(entity);
        }

        await _db.SaveChangesAsync();
        return entity;
    }

    public async Task<bool> DeleteInventoryItemAsync(string id)
    {
        var entity = await _db.InventoryItems.FirstOrDefaultAsync(i => i.Id == id);
        if (entity == null) return false;

        _db.InventoryItems.Remove(entity);
        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<List<WarehouseTransaction>> GetTransactionsAsync(string? type)
    {
        var query = _db.Transactions.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(type) && (type == "IN" || type == "OUT"))
        {
            query = query.Where(t => t.Type == type);
        }

        return await query.OrderByDescending(t => t.CreatedAt).ToListAsync();
    }

    public async Task<WarehouseTransaction?> GetTransactionByIdAsync(string id)
    {
        return await _db.Transactions.Include(t => t.Product).AsNoTracking().FirstOrDefaultAsync(t => t.Id == id);
    }

    public async Task<(bool Success, string Message, WarehouseTransaction? Transaction)> CreateTransactionAsync(TransactionCreateViewModel model)
    {
        var type = model.Type?.ToUpperInvariant() == "OUT" ? "OUT" : "IN";
        if (model.Qty <= 0)
        {
            return (false, "Số lượng phiếu phải lớn hơn 0.", null);
        }

        await using var dbTx = await _db.Database.BeginTransactionAsync();
        try
        {
            var item = await _db.InventoryItems.FirstOrDefaultAsync(i => i.Id == model.ProductId);
            if (item == null)
            {
                return (false, "Không tìm thấy vật tư trong kho.", null);
            }

            if (type == "OUT" && model.Qty > item.Qty)
            {
                return (false, $"Số lượng xuất ({model.Qty} {item.Unit}) vượt quá số lượng tồn hiện tại trong kho ({item.Qty} {item.Unit})!", null);
            }

            item.Qty = type == "IN" ? item.Qty + model.Qty : item.Qty - model.Qty;

            var now = DateTime.Now;
            var prefix = type == "IN" ? "PN-" : "PX-";
            var txId = prefix + Random.Shared.Next(100000, 999999);
            while (await _db.Transactions.AnyAsync(t => t.Id == txId))
            {
                txId = prefix + Random.Shared.Next(100000, 999999);
            }

            var transaction = new WarehouseTransaction
            {
                Id = txId,
                Type = type,
                ProductId = item.Id,
                ProductCode = item.Code,
                ProductName = item.Name,
                Qty = model.Qty,
                Unit = item.Unit,
                Partner = model.Partner.Trim(),
                Note = model.Note?.Trim(),
                Operator = string.IsNullOrWhiteSpace(model.Operator) ? "Thủ kho 3H AUTO" : model.Operator.Trim(),
                Time = now.ToString("dd/MM/yyyy HH:mm"),
                CreatedAt = now
            };

            _db.Transactions.Add(transaction);
            await _db.SaveChangesAsync();
            await dbTx.CommitAsync();

            var sign = type == "IN" ? "+" : "-";
            return (true, $"Đã lập phiếu {txId} ({sign}{model.Qty} {item.Unit} {item.Code}) thành công!", transaction);
        }
        catch (Exception ex)
        {
            await dbTx.RollbackAsync();
            return (false, "Lỗi khi lưu phiếu kho: " + ex.Message, null);
        }
    }

    public async Task<List<RackZoneViewModel>> GetWarehouseRacksAsync()
    {
        var items = await _db.InventoryItems.AsNoTracking().OrderBy(i => i.Location).ToListAsync();
        return ZonesMeta.Select(z => new RackZoneViewModel
        {
            ZoneId = z.Id,
            Title = z.Title,
            Description = z.Desc,
            Capacity = z.Capacity,
            Icon = z.Icon,
            Items = items.Where(i => i.Zone == z.Id).ToList()
        }).ToList();
    }

    public async Task<List<AlertItemViewModel>> GetLowStockAlertsAsync()
    {
        var items = await _db.InventoryItems
            .AsNoTracking()
            .Where(i => i.Qty <= i.MinQty)
            .OrderBy(i => i.Qty)
            .ToListAsync();

        return items.Select(i => new AlertItemViewModel { Item = i }).ToList();
    }

    public async Task<List<Supplier>> GetSuppliersAsync()
    {
        return await _db.Suppliers.AsNoTracking().OrderBy(s => s.Code).ToListAsync();
    }

    public async Task<Supplier?> GetSupplierByCodeAsync(string code)
    {
        return await _db.Suppliers.FirstOrDefaultAsync(s => s.Code == code);
    }

    public async Task<(bool Success, string Message)> SaveSupplierAsync(Supplier supplier, bool isEdit)
    {
        supplier.Code = supplier.Code.Trim().ToUpperInvariant();
        var existing = await _db.Suppliers.FirstOrDefaultAsync(s => s.Code == supplier.Code);

        if (isEdit)
        {
            if (existing == null) return (false, "Không tìm thấy nhà cung cấp cần cập nhật.");
            existing.Name = supplier.Name.Trim();
            existing.ProductGroup = supplier.ProductGroup.Trim();
            existing.Origin = supplier.Origin.Trim();
            existing.Phone = supplier.Phone.Trim();
            existing.Status = supplier.Status.Trim();
            await _db.SaveChangesAsync();
            return (true, $"Đã cập nhật nhà cung cấp {supplier.Code} thành công!");
        }

        if (existing != null)
        {
            return (false, $"Mã nhà cung cấp '{supplier.Code}' đã tồn tại!");
        }

        _db.Suppliers.Add(supplier);
        await _db.SaveChangesAsync();
        return (true, $"Đã thêm nhà cung cấp {supplier.Code} thành công!");
    }

    public async Task<bool> DeleteSupplierAsync(string code)
    {
        var existing = await _db.Suppliers.FirstOrDefaultAsync(s => s.Code == code);
        if (existing == null) return false;
        _db.Suppliers.Remove(existing);
        await _db.SaveChangesAsync();
        return true;
    }

    public async Task ResetDefaultDataAsync()
    {
        await using var dbTx = await _db.Database.BeginTransactionAsync();
        try
        {
            _db.Transactions.RemoveRange(_db.Transactions);
            _db.InventoryItems.RemoveRange(_db.InventoryItems);
            _db.Suppliers.RemoveRange(_db.Suppliers);
            await _db.SaveChangesAsync();

            _db.Suppliers.AddRange(DbInitializer.GetDefaultSuppliers());
            _db.InventoryItems.AddRange(DbInitializer.GetDefaultInventory());
            await _db.SaveChangesAsync();

            _db.Transactions.AddRange(DbInitializer.GetDefaultTransactions());
            await _db.SaveChangesAsync();

            await dbTx.CommitAsync();
        }
        catch
        {
            await dbTx.RollbackAsync();
            throw;
        }
    }

    public async Task<string> ExportInventoryCsvAsync()
    {
        var items = await _db.InventoryItems.AsNoTracking().OrderBy(i => i.Id).ToListAsync();
        var sb = new StringBuilder();
        sb.AppendLine("Ma_SKU,Ma_OEM,Ten_Vat_Tu,Nhom_Hang,Thuong_Hieu,Dong_Xe,Khu_Vuc,Vi_Tri_Ke,Ton_Kho,Ton_Toi_Thieu,DVT,Gia_Von");

        foreach (var i in items)
        {
            var safeName = (i.Name ?? "").Replace("\"", "\"\"");
            var safeCar = (i.CarModel ?? "").Replace("\"", "\"\"");
            sb.AppendLine($"{i.Id},{i.Code},\"{safeName}\",\"{i.Category}\",\"{i.Brand}\",\"{safeCar}\",\"{i.Zone}\",\"{i.Location}\",{i.Qty},{i.MinQty},\"{i.Unit}\",{i.CostPrice:0}");
        }

        return sb.ToString();
    }

    public async Task<SidebarStatsViewModel> GetSidebarStatsAsync(string activeController, string userFullName, string userRole)
    {
        var totalSku = await _db.InventoryItems.CountAsync();
        var lowStock = await _db.InventoryItems.CountAsync(i => i.Qty <= i.MinQty);
        var txCount = await _db.Transactions.CountAsync();

        return new SidebarStatsViewModel
        {
            TotalSku = totalSku,
            LowStockCount = lowStock,
            TransactionCount = txCount,
            ActiveController = activeController,
            UserFullName = userFullName,
            UserRole = userRole
        };
    }
}

