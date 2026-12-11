using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ThreeHAutoWMS.Services;

namespace ThreeHAutoWMS.Controllers;

[Authorize]
public class RacksController : Controller
{
    private readonly IWarehouseService _warehouseService;

    public RacksController(IWarehouseService warehouseService)
    {
        _warehouseService = warehouseService;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        ViewData["PageTitle"] = "Sơ Đồ Khu Vực & Vị Trí Kệ Kho";
        ViewData["PageSubtitle"] = "Định vị trực quan khu vực lưu trữ thiết bị phụ tùng tại KHO SỐ 1 ĐỊA CHỈ .....";

        var zones = await _warehouseService.GetWarehouseRacksAsync();
        return View(zones);
    }
}

