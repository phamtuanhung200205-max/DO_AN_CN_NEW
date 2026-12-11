using ThreeHAutoWMS.ViewModels;

namespace ThreeHAutoWMS.Services;

public interface IAiWarehouseService
{
    Task<AiAssistantViewModel> AnalyzeWarehouseAsync();
    Task<AiChatResponse> AskAssistantAsync(string question, List<AiChatHistoryItem>? history = null);
    Task<(bool Success, string Message)> SaveGeminiSettingsAsync(AiSettingsInput input);
    Task<(bool Success, string Message)> TestGeminiConnectionAsync(string? apiKey, string model);
}
