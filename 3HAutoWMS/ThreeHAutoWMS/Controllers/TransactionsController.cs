using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ThreeHAutoWMS.Services;
using ThreeHAutoWMS.ViewModels;

namespace ThreeHAutoWMS.Controllers;

[Authorize]
public class TransactionsController : Controller
{
    private readonly IWarehouseService _warehouseService;

    public TransactionsController(IWarehouseService warehouseService)
    {
        _warehouseService = warehouseService;
    }

    [HttpGet]
    public async Task<IActionResult> Index(string? type = "all")
    {
        ViewData["PageTitle"] = "Sổ Phiếu Nhập / Xuất Kho Nội Bộ";
        ViewData["PageSubtitle"] = "Quản lý lịch sử chứng từ nhập hàng từ hãng và xuất vật tư cho xưởng dịch vụ / đại lý";

        var filter = (type == "IN" || type == "OUT") ? type : "all";
        var transactions = await _warehouseService.GetTransactionsAsync(filter == "all" ? null : filter);

        var vm = new TransactionIndexViewModel
        {
            Transactions = transactions,
            SelectedType = filter
        };

        return View(vm);
    }

    [HttpGet]
    public async Task<IActionResult> Details(string id)
    {
        var tx = await _warehouseService.GetTransactionByIdAsync(id);
        if (tx == null)
        {
            TempData["ToastError"] = "Không tìm thấy chứng từ kho yêu cầu.";
            return RedirectToAction(nameof(Index));
        }

        ViewData["PageTitle"] = $"Chi Tiết Chứng Từ {tx.Id}";
        ViewData["PageSubtitle"] = tx.Type == "IN" ? "Phiếu Nhập Kho Vật Tư Phụ Tùng 3H AUTO" : "Phiếu Xuất Kho Vật Tư Phụ Tùng 3H AUTO";
        return View(tx);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(TransactionCreateViewModel model)
    {
        if (!ModelState.IsValid)
        {
            TempData["ToastError"] = "Vui lòng nhập đầy đủ thông tin phiếu nhập/xuất kho.";
        }
        else
        {
            var result = await _warehouseService.CreateTransactionAsync(model);
            if (result.Success)
            {
                TempData["ToastSuccess"] = result.Message;
            }
            else
            {
                TempData["ToastError"] = result.Message;
            }
        }

        if (!string.IsNullOrWhiteSpace(model.ReturnUrl) && Url.IsLocalUrl(model.ReturnUrl))
        {
            return Redirect(model.ReturnUrl);
        }

        return RedirectToAction(nameof(Index));
    }
}

