using Microsoft.AspNetCore.Mvc;
using ThreeHAutoWMS.Services;

namespace ThreeHAutoWMS.ViewComponents;

public class TransactionModalViewComponent : ViewComponent
{
    private readonly IWarehouseService _warehouseService;

    public TransactionModalViewComponent(IWarehouseService warehouseService)
    {
        _warehouseService = warehouseService;
    }

    public async Task<IViewComponentResult> InvokeAsync()
    {
        var items = await _warehouseService.GetAllInventoryAsync();
        return View(items);
    }
}

