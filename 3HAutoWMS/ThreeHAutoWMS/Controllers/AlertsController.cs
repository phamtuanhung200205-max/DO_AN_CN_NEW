using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ThreeHAutoWMS.Services;

namespace ThreeHAutoWMS.Controllers;

[Authorize]
public class AlertsController : Controller
{
    private readonly IWarehouseService _warehouseService;

    public AlertsController(IWarehouseService warehouseService)
    {
        _warehouseService = warehouseService;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        ViewData["PageTitle"] = "Cảnh Báo Vật Tư Dưới Định Mức Tối Thiểu";
        ViewData["PageSubtitle"] = "Danh sách các mã phụ tùng sắp hết hoặc đã hết cần lập phiếu nhập bổ sung";

        var alerts = await _warehouseService.GetLowStockAlertsAsync();
        return View(alerts);
    }
}

