using System.Text;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ThreeHAutoWMS.Services;
using ThreeHAutoWMS.ViewModels;

namespace ThreeHAutoWMS.Controllers;

[Authorize]
public class InventoryController : Controller
{
    private readonly IWarehouseService _warehouseService;
    private readonly IWebHostEnvironment _env;

    public InventoryController(IWarehouseService warehouseService, IWebHostEnvironment env)
    {
        _warehouseService = warehouseService;
        _env = env;
    }

    [HttpGet]
    public async Task<IActionResult> Index(
        string? category = "all",
        string? status = "all",
        string? zone = "all",
        string? search = "",
        string? viewMode = "table")
    {
        ViewData["PageTitle"] = "Danh Mục Vật Tư & Kiểm Kê Tồn Kho";
        ViewData["PageSubtitle"] = "Quản lý chi tiết mã SKU, mã OEM, vị trí kệ chứa hàng và giá vốn thiết bị phụ tùng";

        var items = await _warehouseService.GetFilteredInventoryAsync(category, status, zone, search);

        var vm = new InventoryIndexViewModel
        {
            Items = items,
            SelectedCategory = string.IsNullOrWhiteSpace(category) ? "all" : category,
            SelectedStatus = string.IsNullOrWhiteSpace(status) ? "all" : status,
            SelectedZone = string.IsNullOrWhiteSpace(zone) ? "all" : zone,
            SearchQuery = search ?? string.Empty,
            ViewMode = viewMode == "grid" ? "grid" : "table"
        };

        return View(vm);
    }

    [HttpGet]
    public async Task<IActionResult> GetItem(string id)
    {
        var item = await _warehouseService.GetInventoryByIdAsync(id);
        if (item == null) return NotFound();

        return Json(new
        {
            id = item.Id,
            code = item.Code,
            name = item.Name,
            category = item.Category,
            brand = item.Brand,
            carModel = item.CarModel,
            zone = item.Zone,
            location = item.Location,
            qty = item.Qty,
            minQty = item.MinQty,
            unit = item.Unit,
            costPrice = item.CostPrice,
            icon = item.Icon,
            image = item.Image
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Save(InventoryFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            TempData["ToastError"] = "Vui lòng kiểm tra lại thông tin vật tư vừa nhập!";
            return RedirectToAction(nameof(Index));
        }

        var isUpdate = !string.IsNullOrWhiteSpace(model.Id);
        var saved = await _warehouseService.SaveInventoryItemAsync(model, _env.WebRootPath);

        TempData["ToastSuccess"] = isUpdate
            ? $"Đã cập nhật thông tin mã vật tư {saved.Code} ({saved.Id}) thành công!"
            : $"Đã thêm vật tư mới {saved.Code} ({saved.Id}) vào kho!";

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string id)
    {
        var item = await _warehouseService.GetInventoryByIdAsync(id);
        if (item == null)
        {
            TempData["ToastError"] = "Không tìm thấy mã vật tư cần xóa.";
            return RedirectToAction(nameof(Index));
        }

        await _warehouseService.DeleteInventoryItemAsync(id);
        TempData["ToastSuccess"] = $"Đã xóa mã vật tư {item.Code} khỏi kho.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> ExportCsv()
    {
        var csv = await _warehouseService.ExportInventoryCsvAsync();
        var bytes = Encoding.UTF8.GetPreamble().Concat(Encoding.UTF8.GetBytes(csv)).ToArray();
        return File(bytes, "text/csv; charset=utf-8", "Bao_Cao_Ton_Kho_3H_AUTO.csv");
    }
}

