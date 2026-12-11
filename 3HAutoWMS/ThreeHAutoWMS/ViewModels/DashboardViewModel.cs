using ThreeHAutoWMS.Models;

namespace ThreeHAutoWMS.ViewModels;

public class CategoryBreakdownItem
{
    public string Name { get; set; } = string.Empty;
    public string Icon { get; set; } = "fa-gears";
    public string ColorClass { get; set; } = "bg-brand-primary";
    public int SkuCount { get; set; }
    public int TotalUnits { get; set; }
    public decimal TotalValue { get; set; }
    public int Percentage { get; set; }
}

public class DashboardViewModel
{
    public int TotalSku { get; set; }
    public int TotalUnits { get; set; }
    public decimal TotalValue { get; set; }
    public int LowStockCount { get; set; }
    public int OutOfStockCount { get; set; }
    public int TransactionCount { get; set; }
    public int InTransactionCount { get; set; }
    public int OutTransactionCount { get; set; }

    public List<CategoryBreakdownItem> CategoryBreakdown { get; set; } = new();
    public List<InventoryItem> LowStockItems { get; set; } = new();
    public List<WarehouseTransaction> RecentTransactions { get; set; } = new();
}

