using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using ThreeHAutoWMS.Services;

namespace ThreeHAutoWMS.ViewComponents;

public class SidebarViewComponent : ViewComponent
{
    private readonly IWarehouseService _warehouseService;

    public SidebarViewComponent(IWarehouseService warehouseService)
    {
        _warehouseService = warehouseService;
    }

    public async Task<IViewComponentResult> InvokeAsync()
    {
        var controller = RouteData.Values["controller"]?.ToString() ?? "Dashboard";
        var fullName = HttpContext.User.FindFirstValue(ClaimTypes.GivenName) ?? "Quản Trị Kho 3H AUTO";
        var role = HttpContext.User.FindFirstValue(ClaimTypes.Role) ?? "Thủ kho / Admin";
        var stats = await _warehouseService.GetSidebarStatsAsync(controller, fullName, role);
        return View(stats);
    }
}

