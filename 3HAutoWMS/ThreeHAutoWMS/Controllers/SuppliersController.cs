using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ThreeHAutoWMS.Models;
using ThreeHAutoWMS.Services;

namespace ThreeHAutoWMS.Controllers;

[Authorize]
public class SuppliersController : Controller
{
    private readonly IWarehouseService _warehouseService;

    public SuppliersController(IWarehouseService warehouseService)
    {
        _warehouseService = warehouseService;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        ViewData["PageTitle"] = "Danh Sách Nhà Cung Cấp & Hãng Phụ Tùng";
        ViewData["PageSubtitle"] = "Thông tin đối tác cung ứng linh kiện OEM & thiết bị Gara chính hãng";

        var suppliers = await _warehouseService.GetSuppliersAsync();
        return View(suppliers);
    }

    [HttpGet]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> GetSupplier(string code)
    {
        var supplier = await _warehouseService.GetSupplierByCodeAsync(code);
        if (supplier == null) return NotFound();
        return Json(supplier);
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Save(Supplier supplier, bool isEdit = false)
    {
        if (!ModelState.IsValid)
        {
            TempData["ToastError"] = "Vui lòng nhập đầy đủ thông tin nhà cung cấp.";
            return RedirectToAction(nameof(Index));
        }

        var result = await _warehouseService.SaveSupplierAsync(supplier, isEdit);
        if (result.Success)
            TempData["ToastSuccess"] = result.Message;
        else
            TempData["ToastError"] = result.Message;

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string code)
    {
        var ok = await _warehouseService.DeleteSupplierAsync(code);
        if (ok)
            TempData["ToastSuccess"] = $"Đã xóa nhà cung cấp {code}.";
        else
            TempData["ToastError"] = "Không tìm thấy nhà cung cấp cần xóa.";

        return RedirectToAction(nameof(Index));
    }
}

