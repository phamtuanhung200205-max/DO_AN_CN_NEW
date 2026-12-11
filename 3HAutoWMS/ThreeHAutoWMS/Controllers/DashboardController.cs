using System.Diagnostics;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ThreeHAutoWMS.Models;
using ThreeHAutoWMS.Services;

namespace ThreeHAutoWMS.Controllers;

[Authorize]
public class DashboardController : Controller
{
    private readonly IWarehouseService _warehouseService;

    public DashboardController(IWarehouseService warehouseService)
    {
        _warehouseService = warehouseService;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        ViewData["PageTitle"] = "Tổng Quan Kho Thiết Bị & Phụ Tùng";
        ViewData["PageSubtitle"] = "Theo dõi số lượng tồn kho, vị trí kệ, cảnh báo định mức và điều phối nhập/xuất vật tư";

        var model = await _warehouseService.GetDashboardAsync();
        return View(model);
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ResetData()
    {
        await _warehouseService.ResetDefaultDataAsync();
        TempData["ToastSuccess"] = "Đã khôi phục toàn bộ dữ liệu kho mặc định trong SQL Server.";
        return RedirectToAction(nameof(Index));
    }

    [AllowAnonymous]
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}

