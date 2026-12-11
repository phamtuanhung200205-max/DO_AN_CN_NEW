namespace ThreeHAutoWMS.ViewModels;

public class AiAlertItem
{
    public string Severity { get; set; } = "WARNING"; // CRITICAL, WARNING, INFO
    public string Category { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Recommendation { get; set; } = string.Empty;
    public string? ProductId { get; set; }
    public string? ProductCode { get; set; }
    public string? SuggestedActionType { get; set; } // "IN" hoặc "OUT"
    public int SuggestedQty { get; set; }
    public string? SuggestedPartner { get; set; }
}

public class AiReorderRecommendation
{
    public string ProductId { get; set; } = string.Empty;
    public string ProductCode { get; set; } = string.Empty;
    public string ProductName { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string Location { get; set; } = string.Empty;
    public string Unit { get; set; } = "Cái";
    public int CurrentQty { get; set; }
    public int MinQty { get; set; }
    public int TotalOutboundQty { get; set; }
    public int RecommendedImportQty { get; set; }
    public decimal UnitCostPrice { get; set; }
    public decimal EstimatedBudget => RecommendedImportQty * UnitCostPrice;
    public string Priority { get; set; } = "CAO";
    public string SuggestedSupplier { get; set; } = string.Empty;
    public string Reason { get; set; } = string.Empty;
}

public class AiOutboundInsight
{
    public string ProductId { get; set; } = string.Empty;
    public string ProductCode { get; set; } = string.Empty;
    public string ProductName { get; set; } = string.Empty;
    public string Unit { get; set; } = "Cái";
    public int CurrentQty { get; set; }
    public int MinQty { get; set; }
    public decimal StockValue { get; set; }
    public int OutboundCount { get; set; }
    public int OutboundUnits { get; set; }
    public string AdviceType { get; set; } = string.Empty;
    public string AdviceNote { get; set; } = string.Empty;
}

public class AiAssistantViewModel
{
    public int HealthScore { get; set; }
    public string HealthGrade { get; set; } = "Tốt";
    public string HealthSummary { get; set; } = string.Empty;

    public int CriticalAlertCount { get; set; }
    public int WarningAlertCount { get; set; }
    public int InfoAlertCount { get; set; }

    public int TotalSku { get; set; }
    public int TotalUnits { get; set; }
    public decimal TotalInventoryValue { get; set; }
    public decimal TotalEstimatedImportBudget { get; set; }

    public bool IsGeminiEnabled { get; set; }
    public string CurrentModel { get; set; } = "gemini-2.5-flash";
    public string MaskedApiKey { get; set; } = string.Empty;
    public string EngineLabel { get; set; } = "3H Auto Local AI Engine (SQL Server Real-time)";
    public DateTime AnalyzedAt { get; set; } = DateTime.Now;

    public List<AiAlertItem> Alerts { get; set; } = new();
    public List<AiReorderRecommendation> ReorderRecommendations { get; set; } = new();
    public List<AiOutboundInsight> OutboundInsights { get; set; } = new();
}

public class AiChatHistoryItem
{
    public string Role { get; set; } = "user"; // "user" hoặc "model"
    public string Text { get; set; } = string.Empty;
}

public class AiChatRequest
{
    public string Message { get; set; } = string.Empty;
    public List<AiChatHistoryItem>? History { get; set; }
}

public class AiChatResponse
{
    public bool Success { get; set; } = true;
    public string Reply { get; set; } = string.Empty;
    public string Source { get; set; } = "Local AI Engine";
    public string Timestamp { get; set; } = DateTime.Now.ToString("HH:mm");
}

public class AiSettingsInput
{
    public string? ApiKey { get; set; }
    public string Model { get; set; } = "gemini-2.5-flash";
    public bool ClearKey { get; set; }
}
