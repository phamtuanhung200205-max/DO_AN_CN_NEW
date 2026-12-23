using System.ComponentModel.DataAnnotations;
using ThreeHAutoWMS.Models;

namespace ThreeHAutoWMS.ViewModels;

public class TransactionIndexViewModel
{
    public List<WarehouseTransaction> Transactions { get; set; } = new();
    public string SelectedType { get; set; } = "all";
}

public class TransactionCreateViewModel
{
    [Required]
    public string Type { get; set; } = "IN";

    [Required(ErrorMessage = "Vui lòng chọn vật tư")]
    public string ProductId { get; set; } = string.Empty;

    [Range(1, int.MaxValue, ErrorMessage = "Số lượng phải lớn hơn 0")]
    public int Qty { get; set; } = 5;

    [Required(ErrorMessage = "Vui lòng nhập đối tác / bộ phận")]
    public string Partner { get; set; } = string.Empty;

    public string? Note { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập người lập phiếu")]
    public string Operator { get; set; } = "Thủ kho 3H AUTO";

    public string? ReturnUrl { get; set; }
}

public class RackZoneViewModel
{
    public string ZoneId { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int Capacity { get; set; }
    public string Icon { get; set; } = "fa-warehouse";
    public List<InventoryItem> Items { get; set; } = new();
    public int TotalUnits => Items.Sum(i => i.Qty);
    public int FillPercentage => Math.Min(100, (int)Math.Round((double)TotalUnits / Math.Max(1, Capacity) * 100));
}

public class AlertItemViewModel
{
    public InventoryItem Item { get; set; } = new();
    public int RecommendedOrderQty => Math.Max(5, (Item.MinQty * 2) - Item.Qty);
}

public class DatabaseConsoleViewModel
{
    public bool IsPostgreSql { get; set; }
    public string ProviderLabel => IsPostgreSql ? "PostgreSQL" : "SQL Server";
    public string ServerName { get; set; } = string.Empty;
    public string DatabaseName { get; set; } = string.Empty;
    public bool IsConnected { get; set; }
    public int InventoryCount { get; set; }
    public int TransactionCount { get; set; }
    public int SupplierCount { get; set; }
    public int UserCount { get; set; }

    public string SqlQuery { get; set; } = "SELECT Id, Code, Name, Category, Location, Qty, MinQty, Unit, CostPrice FROM Inventory;";
    public List<string> Columns { get; set; } = new();
    public List<List<string?>> Rows { get; set; } = new();
    public string SummaryMessage { get; set; } = "Sẵn sàng thực thi câu lệnh SQL.";
    public string? ErrorMessage { get; set; }
}

public class SidebarStatsViewModel
{
    public int TotalSku { get; set; }
    public int TransactionCount { get; set; }
    public int LowStockCount { get; set; }
    public string ActiveController { get; set; } = "Dashboard";
    public string UserRole { get; set; } = "Thủ kho / Admin";
    public string UserFullName { get; set; } = "Quản Trị Kho 3H AUTO";
}

