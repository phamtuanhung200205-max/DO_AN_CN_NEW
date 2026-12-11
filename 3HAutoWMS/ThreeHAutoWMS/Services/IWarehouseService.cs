using ThreeHAutoWMS.Models;
using ThreeHAutoWMS.ViewModels;

namespace ThreeHAutoWMS.Services;

public interface IWarehouseService
{
    Task<DashboardViewModel> GetDashboardAsync();
    Task<List<InventoryItem>> GetFilteredInventoryAsync(string? category, string? status, string? zone, string? search);
    Task<InventoryItem?> GetInventoryByIdAsync(string id);
    Task<List<InventoryItem>> GetAllInventoryAsync();
    Task<InventoryItem> SaveInventoryItemAsync(InventoryFormViewModel model, string webRootPath);
    Task<bool> DeleteInventoryItemAsync(string id);

    Task<List<WarehouseTransaction>> GetTransactionsAsync(string? type);
    Task<WarehouseTransaction?> GetTransactionByIdAsync(string id);
    Task<(bool Success, string Message, WarehouseTransaction? Transaction)> CreateTransactionAsync(TransactionCreateViewModel model);

    Task<List<RackZoneViewModel>> GetWarehouseRacksAsync();
    Task<List<AlertItemViewModel>> GetLowStockAlertsAsync();

    Task<List<Supplier>> GetSuppliersAsync();
    Task<Supplier?> GetSupplierByCodeAsync(string code);
    Task<(bool Success, string Message)> SaveSupplierAsync(Supplier supplier, bool isEdit);
    Task<bool> DeleteSupplierAsync(string code);

    Task ResetDefaultDataAsync();
    Task<string> ExportInventoryCsvAsync();
    Task<SidebarStatsViewModel> GetSidebarStatsAsync(string activeController, string userFullName, string userRole);
}

