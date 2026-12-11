using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ThreeHAutoWMS.Services;
using ThreeHAutoWMS.ViewModels;

namespace ThreeHAutoWMS.Controllers;

[Authorize]
public class AiAssistantController : Controller
{
    private readonly IAiWarehouseService _aiService;

    public AiAssistantController(IAiWarehouseService aiService)
    {
        _aiService = aiService;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        ViewData["PageTitle"] = "Trợ Lý AI Theo Dõi, Cảnh Báo & Tư Vấn Nhập/Xuất Kho";
        ViewData["PageSubtitle"] = "Phân tích sức khỏe tồn kho thời gian thực, phát hiện nguy cơ cạn hàng, tối ưu vốn đọng và đề xuất kế hoạch nhập/xuất tự động";

        var model = await _aiService.AnalyzeWarehouseAsync();
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Ask([FromBody] AiChatRequest request)
    {
        var response = await _aiService.AskAssistantAsync(
            request?.Message ?? string.Empty,
            request?.History);
        return Json(response);
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SaveSettings(AiSettingsInput input)
    {
        var result = await _aiService.SaveGeminiSettingsAsync(input);
        if (result.Success)
            TempData["ToastSuccess"] = result.Message;
        else
            TempData["ToastError"] = result.Message;

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> TestGemini([FromBody] AiSettingsInput input)
    {
        var result = await _aiService.TestGeminiConnectionAsync(input?.ApiKey, input?.Model ?? "gemini-2.5-flash");
        return Json(new { success = result.Success, message = result.Message });
    }

    [HttpGet]
    public async Task<IActionResult> QuickSummary()
    {
        var analysis = await _aiService.AnalyzeWarehouseAsync();
        return Json(new
        {
            healthScore = analysis.HealthScore,
            healthGrade = analysis.HealthGrade,
            criticalCount = analysis.CriticalAlertCount,
            warningCount = analysis.WarningAlertCount,
            estimatedImportBudget = analysis.TotalEstimatedImportBudget,
            isGeminiEnabled = analysis.IsGeminiEnabled,
            engineLabel = analysis.EngineLabel
        });
    }
}
