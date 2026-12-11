using System.Globalization;
using System.Text;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using ThreeHAutoWMS.Data;
using ThreeHAutoWMS.Models;
using ThreeHAutoWMS.ViewModels;

namespace ThreeHAutoWMS.Services;

public class AiWarehouseService : IAiWarehouseService
{
    private readonly AppDbContext _db;
    private readonly IConfiguration _config;
    private readonly HttpClient _httpClient;
    private readonly IWebHostEnvironment _env;
    private readonly ILogger<AiWarehouseService> _logger;

    private static readonly CultureInfo ViCulture = new("vi-VN");

    private class StoredAiSettings
    {
        public string? GeminiApiKey { get; set; }
        public string Model { get; set; } = "gemini-2.5-flash";
    }

    public AiWarehouseService(
        AppDbContext db,
        IConfiguration config,
        HttpClient httpClient,
        IWebHostEnvironment env,
        ILogger<AiWarehouseService> logger)
    {
        _db = db;
        _config = config;
        _httpClient = httpClient;
        _env = env;
        _logger = logger;
    }

    private string SettingsFilePath => Path.Combine(_env.ContentRootPath, "App_Data", "ai_settings.json");

    private StoredAiSettings LoadEffectiveSettings()
    {
        var result = new StoredAiSettings
        {
            GeminiApiKey = _config["AiSettings:GeminiApiKey"],
            Model = string.IsNullOrWhiteSpace(_config["AiSettings:Model"]) ? "gemini-2.5-flash" : _config["AiSettings:Model"]!
        };

        try
        {
            if (File.Exists(SettingsFilePath))
            {
                var json = File.ReadAllText(SettingsFilePath);
                var stored = JsonSerializer.Deserialize<StoredAiSettings>(json);
                if (stored != null)
                {
                    if (!string.IsNullOrWhiteSpace(stored.Model))
                        result.Model = stored.Model.Trim();
                    // File runtime ưu tiên cao hơn appsettings.json
                    result.GeminiApiKey = stored.GeminiApiKey;
                }
            }
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Không thể đọc file cấu hình App_Data/ai_settings.json.");
        }

        result.GeminiApiKey = string.IsNullOrWhiteSpace(result.GeminiApiKey) ? null : result.GeminiApiKey.Trim();
        return result;
    }

    private static string MaskKey(string? key)
    {
        if (string.IsNullOrWhiteSpace(key)) return string.Empty;
        if (key.Length <= 10) return "••••••••";
        return $"{key[..6]}••••••••{key[^4..]}";
    }

    public async Task<(bool Success, string Message)> SaveGeminiSettingsAsync(AiSettingsInput input)
    {
        var dir = Path.GetDirectoryName(SettingsFilePath)!;
        Directory.CreateDirectory(dir);

        var current = LoadEffectiveSettings();
        var model = string.IsNullOrWhiteSpace(input.Model) ? "gemini-2.5-flash" : input.Model.Trim();

        string? keyToSave;
        if (input.ClearKey)
        {
            keyToSave = string.Empty;
        }
        else if (!string.IsNullOrWhiteSpace(input.ApiKey))
        {
            keyToSave = input.ApiKey.Trim();
        }
        else
        {
            keyToSave = current.GeminiApiKey ?? string.Empty;
        }

        var stored = new StoredAiSettings
        {
            GeminiApiKey = keyToSave,
            Model = model
        };

        var json = JsonSerializer.Serialize(stored, new JsonSerializerOptions { WriteIndented = true });
        await File.WriteAllTextAsync(SettingsFilePath, json, Encoding.UTF8);

        if (string.IsNullOrWhiteSpace(keyToSave))
        {
            return (true, "Đã xóa API Key và chuyển về chế độ 3H Auto Local AI Engine.");
        }

        return (true, $"Đã lưu cấu hình Google Gemini ({model}) thành công! Trợ lý AI đã kích hoạt chế độ tạo sinh nâng cao.");
    }

    public async Task<(bool Success, string Message)> TestGeminiConnectionAsync(string? apiKey, string model)
    {
        var effective = LoadEffectiveSettings();
        var key = !string.IsNullOrWhiteSpace(apiKey) ? apiKey.Trim() : effective.GeminiApiKey;
        var targetModel = string.IsNullOrWhiteSpace(model) ? effective.Model : model.Trim();

        if (string.IsNullOrWhiteSpace(key))
        {
            return (false, "Chưa có Gemini API Key. Vui lòng dán API Key từ Google AI Studio trước khi kiểm tra.");
        }

        try
        {
            var endpoint = $"https://generativelanguage.googleapis.com/v1beta/models/{targetModel}:generateContent?key={key}";
            var payload = new
            {
                contents = new[]
                {
                    new { parts = new[] { new { text = "Trả lời đúng 1 câu ngắn bằng tiếng Việt xác nhận đã kết nối thành công với 3H AUTO WMS." } } }
                }
            };

            using var content = new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json");
            using var resp = await _httpClient.PostAsync(endpoint, content);
            var body = await resp.Content.ReadAsStringAsync();

            if (!resp.IsSuccessStatusCode)
            {
                var errDetail = TryExtractGeminiError(body) ?? $"HTTP {(int)resp.StatusCode}";
                return (false, $"Kết nối Gemini thất bại ({errDetail}). Vui lòng kiểm tra lại API Key hoặc tên model.");
            }

            using var doc = JsonDocument.Parse(body);
            var reply = doc.RootElement
                .GetProperty("candidates")[0]
                .GetProperty("content")
                .GetProperty("parts")[0]
                .GetProperty("text")
                .GetString();

            return (true, $"Kết nối Google Gemini ({targetModel}) thành công! Phản hồi: \"{reply?.Trim()}\"");
        }
        catch (Exception ex)
        {
            return (false, "Lỗi mạng khi kết nối tới Google Gemini API: " + ex.Message);
        }
    }

    private static string? TryExtractGeminiError(string body)
    {
        try
        {
            using var doc = JsonDocument.Parse(body);
            if (doc.RootElement.TryGetProperty("error", out var err) &&
                err.TryGetProperty("message", out var msg))
            {
                return msg.GetString();
            }
        }
        catch { }
        return null;
    }

    private static string FormatVnd(decimal amount) => string.Format(ViCulture, "{0:N0} đ", amount);

    private static string MatchSupplierName(InventoryItem item, List<Supplier> suppliers)
    {
        if (!suppliers.Any()) return $"Nhà phân phối {item.Brand}";

        var brandLower = (item.Brand ?? "").ToLowerInvariant();
        var catLower = (item.Category ?? "").ToLowerInvariant();

        var byBrand = suppliers.FirstOrDefault(s =>
            brandLower.Split(' ', '(', ')', '&', '/', '-').Any(token =>
                token.Length >= 3 &&
                (s.Name.ToLowerInvariant().Contains(token) || s.Code.ToLowerInvariant().Contains(token))));

        if (byBrand != null) return byBrand.Name;

        var byGroup = suppliers.FirstOrDefault(s =>
            catLower.Split(' ', '&').Any(token =>
                token.Length >= 3 && s.ProductGroup.ToLowerInvariant().Contains(token)));

        return byGroup?.Name ?? suppliers.First().Name;
    }

    public async Task<AiAssistantViewModel> AnalyzeWarehouseAsync()
    {
        var items = await _db.InventoryItems.AsNoTracking().OrderBy(i => i.Qty).ToListAsync();
        var transactions = await _db.Transactions.AsNoTracking().OrderByDescending(t => t.CreatedAt).ToListAsync();
        var suppliers = await _db.Suppliers.AsNoTracking().ToListAsync();

        var alerts = new List<AiAlertItem>();
        var reorders = new List<AiReorderRecommendation>();
        var insights = new List<AiOutboundInsight>();

        var outboundByProduct = transactions
            .Where(t => t.Type == "OUT")
            .GroupBy(t => t.ProductId)
            .ToDictionary(g => g.Key, g => new { Count = g.Count(), TotalQty = g.Sum(x => x.Qty) });

        foreach (var item in items)
        {
            outboundByProduct.TryGetValue(item.Id, out var outStats);
            var outQty = outStats?.TotalQty ?? 0;
            var outCount = outStats?.Count ?? 0;
            var supplierName = MatchSupplierName(item, suppliers);

            if (item.Qty <= 0)
            {
                var targetStock = Math.Max(item.MinQty * 2, item.MinQty + outQty);
                var recQty = Math.Max(6, targetStock);

                alerts.Add(new AiAlertItem
                {
                    Severity = "CRITICAL",
                    Category = "Hết hàng trong kho",
                    Title = $"[{item.Code}] {item.Name}",
                    Description = $"Tồn kho hiện tại = 0 {item.Unit} (định mức tối thiểu {item.MinQty} {item.Unit}). " +
                                  (outQty > 0 ? $"Đã phát sinh xuất {outQty} {item.Unit} gần đây — nguy cơ gián đoạn cấp vật tư cho xưởng." : "Cần bổ sung ngay để đảm bảo sẵn sàng phục vụ gara."),
                    Recommendation = $"Đề xuất nhập gấp +{recQty} {item.Unit} từ {supplierName} (dự trù {FormatVnd(recQty * item.CostPrice)}).",
                    ProductId = item.Id,
                    ProductCode = item.Code,
                    SuggestedActionType = "IN",
                    SuggestedQty = recQty,
                    SuggestedPartner = supplierName
                });

                reorders.Add(new AiReorderRecommendation
                {
                    ProductId = item.Id,
                    ProductCode = item.Code,
                    ProductName = item.Name,
                    Category = item.Category,
                    Location = item.Location,
                    Unit = item.Unit,
                    CurrentQty = item.Qty,
                    MinQty = item.MinQty,
                    TotalOutboundQty = outQty,
                    RecommendedImportQty = recQty,
                    UnitCostPrice = item.CostPrice,
                    Priority = "KHẨN CẤP",
                    SuggestedSupplier = supplierName,
                    Reason = $"Đã cạn tồn kho (0/{item.MinQty}), cần nhập bổ sung ngay."
                });
            }
            else if (item.Qty <= item.MinQty)
            {
                var safetyTarget = Math.Max(item.MinQty * 2, item.MinQty + outQty);
                var recQty = Math.Max(4, safetyTarget - item.Qty);

                alerts.Add(new AiAlertItem
                {
                    Severity = "WARNING",
                    Category = "Chạm ngưỡng định mức",
                    Title = $"[{item.Code}] {item.Name}",
                    Description = $"Chỉ còn {item.Qty} {item.Unit} tại {item.Location} (định mức tối thiểu: {item.MinQty} {item.Unit}).",
                    Recommendation = $"Nên lập phiếu nhập +{recQty} {item.Unit} từ {supplierName} để đưa tồn về mức an toàn ({item.Qty + recQty} {item.Unit}).",
                    ProductId = item.Id,
                    ProductCode = item.Code,
                    SuggestedActionType = "IN",
                    SuggestedQty = recQty,
                    SuggestedPartner = supplierName
                });

                reorders.Add(new AiReorderRecommendation
                {
                    ProductId = item.Id,
                    ProductCode = item.Code,
                    ProductName = item.Name,
                    Category = item.Category,
                    Location = item.Location,
                    Unit = item.Unit,
                    CurrentQty = item.Qty,
                    MinQty = item.MinQty,
                    TotalOutboundQty = outQty,
                    RecommendedImportQty = recQty,
                    UnitCostPrice = item.CostPrice,
                    Priority = "CAO",
                    SuggestedSupplier = supplierName,
                    Reason = $"Tồn thực tế ({item.Qty}) <= Min ({item.MinQty}), cần đặt hàng sớm."
                });
            }
            else if (item.Qty <= item.MinQty + 2)
            {
                var recQty = Math.Max(4, item.MinQty);
                reorders.Add(new AiReorderRecommendation
                {
                    ProductId = item.Id,
                    ProductCode = item.Code,
                    ProductName = item.Name,
                    Category = item.Category,
                    Location = item.Location,
                    Unit = item.Unit,
                    CurrentQty = item.Qty,
                    MinQty = item.MinQty,
                    TotalOutboundQty = outQty,
                    RecommendedImportQty = recQty,
                    UnitCostPrice = item.CostPrice,
                    Priority = "TRUNG BÌNH",
                    SuggestedSupplier = supplierName,
                    Reason = $"Sắp tiệm cận ngưỡng cảnh báo ({item.Qty}/{item.MinQty}), nên theo dõi nhập kế hoạch."
                });
            }

            if (item.MinQty > 0 && item.Qty >= item.MinQty * 3)
            {
                alerts.Add(new AiAlertItem
                {
                    Severity = "INFO",
                    Category = "Tồn kho cao / Tối ưu vốn",
                    Title = $"[{item.Code}] {item.Name}",
                    Description = $"Đang tồn {item.Qty} {item.Unit} (gấp {(double)item.Qty / item.MinQty:0.0} lần định mức Min), giá trị tồn {FormatVnd(item.TotalValue)}.",
                    Recommendation = "Tạm ngưng nhập thêm mã này; ưu tiên xuất điều phối cho xưởng dịch vụ hoặc chào đơn sỉ đại lý liên kết.",
                    ProductId = item.Id,
                    ProductCode = item.Code,
                    SuggestedActionType = "OUT",
                    SuggestedQty = Math.Max(2, item.Qty / 4),
                    SuggestedPartner = "Đại lý Gara Liên Kết"
                });

                insights.Add(new AiOutboundInsight
                {
                    ProductId = item.Id,
                    ProductCode = item.Code,
                    ProductName = item.Name,
                    Unit = item.Unit,
                    CurrentQty = item.Qty,
                    MinQty = item.MinQty,
                    StockValue = item.TotalValue,
                    OutboundCount = outCount,
                    OutboundUnits = outQty,
                    AdviceType = "Tồn cao / Vốn đọng",
                    AdviceNote = $"Tồn gấp {(double)item.Qty / item.MinQty:0.0}x định mức. Hạn chế nhập thêm, ưu tiên đẩy xuất sỉ/xưởng."
                });
            }
            else if (outQty > 0)
            {
                insights.Add(new AiOutboundInsight
                {
                    ProductId = item.Id,
                    ProductCode = item.Code,
                    ProductName = item.Name,
                    Unit = item.Unit,
                    CurrentQty = item.Qty,
                    MinQty = item.MinQty,
                    StockValue = item.TotalValue,
                    OutboundCount = outCount,
                    OutboundUnits = outQty,
                    AdviceType = "Nhu cầu xuất cao",
                    AdviceNote = $"Phát sinh {outCount} phiếu xuất ({outQty} {item.Unit}). Duy trì tồn tối thiểu >= {Math.Max(item.MinQty, outQty)} {item.Unit}."
                });
            }
            else if (item.TotalValue >= 15_000_000m)
            {
                insights.Add(new AiOutboundInsight
                {
                    ProductId = item.Id,
                    ProductCode = item.Code,
                    ProductName = item.Name,
                    Unit = item.Unit,
                    CurrentQty = item.Qty,
                    MinQty = item.MinQty,
                    StockValue = item.TotalValue,
                    OutboundCount = outCount,
                    OutboundUnits = outQty,
                    AdviceType = "Giá trị vốn lớn",
                    AdviceNote = $"Chiếm {FormatVnd(item.TotalValue)} vốn kho, chưa có giao dịch xuất gần đây. Nên kiểm kê định kỳ."
                });
            }
        }

        var totalSku = items.Count;
        var outOfStock = items.Count(i => i.Qty <= 0);
        var lowStockOnly = items.Count(i => i.Qty > 0 && i.Qty <= i.MinQty);
        var overStock = items.Count(i => i.MinQty > 0 && i.Qty >= i.MinQty * 3);

        int score = 100;
        if (totalSku > 0)
        {
            score -= outOfStock * 18;
            score -= lowStockOnly * 10;
            score -= overStock * 4;
            score = Math.Clamp(score, 15, 100);
        }

        string grade;
        string summary;
        if (score >= 85)
        {
            grade = "Rất Tốt";
            summary = "Kho vận hành ổn định, hầu hết mã vật tư đều đảm bảo định mức an toàn.";
        }
        else if (score >= 65)
        {
            grade = "Khá — Cần bổ sung";
            summary = $"Phát hiện {outOfStock} mã hết hàng và {lowStockOnly} mã sắp hết. Nên lập phiếu nhập bổ sung sớm theo kế hoạch AI bên dưới.";
        }
        else
        {
            grade = "Cảnh Báo Cao";
            summary = $"Có {outOfStock} mã đã hết hàng và {lowStockOnly} mã dưới định mức tối thiểu — cần xử lý nhập kho khẩn cấp để tránh gián đoạn dịch vụ.";
        }

        var settings = LoadEffectiveSettings();
        var hasGemini = !string.IsNullOrWhiteSpace(settings.GeminiApiKey);
        var orderedAlerts = alerts
            .OrderBy(a => a.Severity == "CRITICAL" ? 0 : (a.Severity == "WARNING" ? 1 : 2))
            .ToList();

        return new AiAssistantViewModel
        {
            HealthScore = score,
            HealthGrade = grade,
            HealthSummary = summary,
            CriticalAlertCount = orderedAlerts.Count(a => a.Severity == "CRITICAL"),
            WarningAlertCount = orderedAlerts.Count(a => a.Severity == "WARNING"),
            InfoAlertCount = orderedAlerts.Count(a => a.Severity == "INFO"),
            TotalSku = totalSku,
            TotalUnits = items.Sum(i => i.Qty),
            TotalInventoryValue = items.Sum(i => i.TotalValue),
            TotalEstimatedImportBudget = reorders.Sum(r => r.EstimatedBudget),
            IsGeminiEnabled = hasGemini,
            CurrentModel = settings.Model,
            MaskedApiKey = MaskKey(settings.GeminiApiKey),
            EngineLabel = hasGemini
                ? $"Google Gemini ({settings.Model}) + SQL Server Live"
                : "3H Auto Local AI Engine (SQL Server Real-time)",
            AnalyzedAt = DateTime.Now,
            Alerts = orderedAlerts,
            ReorderRecommendations = reorders.OrderBy(r => r.Priority == "KHẨN CẤP" ? 0 : (r.Priority == "CAO" ? 1 : 2)).ToList(),
            OutboundInsights = insights.OrderByDescending(i => i.StockValue).ToList()
        };
    }

    public async Task<AiChatResponse> AskAssistantAsync(string question, List<AiChatHistoryItem>? history = null)
    {
        if (string.IsNullOrWhiteSpace(question))
        {
            return new AiChatResponse
            {
                Success = false,
                Reply = "Vui lòng nhập câu hỏi hoặc chọn một gợi ý nhanh để Trợ lý AI phân tích kho."
            };
        }

        var analysis = await AnalyzeWarehouseAsync();
        var items = await _db.InventoryItems.AsNoTracking().ToListAsync();
        var transactions = await _db.Transactions.AsNoTracking().OrderByDescending(t => t.CreatedAt).Take(15).ToListAsync();
        var suppliers = await _db.Suppliers.AsNoTracking().ToListAsync();

        var settings = LoadEffectiveSettings();
        if (!string.IsNullOrWhiteSpace(settings.GeminiApiKey))
        {
            var (geminiReply, geminiError) = await TryAskGeminiAsync(
                settings.GeminiApiKey,
                settings.Model,
                question,
                history,
                analysis,
                items,
                transactions,
                suppliers);

            if (!string.IsNullOrWhiteSpace(geminiReply))
            {
                return new AiChatResponse
                {
                    Success = true,
                    Reply = geminiReply,
                    Source = $"Google Gemini ({settings.Model})"
                };
            }

            // Fallback về Local Engine kèm chú thích lỗi Gemini để thủ kho biết
            var fallback = BuildLocalAiReply(question, analysis, items, transactions, suppliers);
            return new AiChatResponse
            {
                Success = true,
                Reply = $"*(Lưu ý: Không gọi được Gemini API — {geminiError}. Đã tự động chuyển sang 3H Auto Local AI Engine)*\n\n{fallback}",
                Source = "Local AI (Fallback)"
            };
        }

        var localReply = BuildLocalAiReply(question, analysis, items, transactions, suppliers);
        return new AiChatResponse
        {
            Success = true,
            Reply = localReply,
            Source = "3H Auto AI Engine"
        };
    }

    private string BuildLocalAiReply(
        string question,
        AiAssistantViewModel analysis,
        List<InventoryItem> items,
        List<WarehouseTransaction> recentTx,
        List<Supplier> suppliers)
    {
        var q = question.Trim().ToLowerInvariant();
        var sb = new StringBuilder();

        var matchedItems = items.Where(i =>
            q.Contains(i.Code.ToLowerInvariant()) ||
            q.Contains(i.Id.ToLowerInvariant()) ||
            (!string.IsNullOrWhiteSpace(i.CarModel) &&
                i.CarModel.ToLowerInvariant().Split(',', '/').Any(car =>
                    car.Trim().Length >= 3 && q.Contains(car.Trim()))) ||
            i.Brand.ToLowerInvariant().Split(' ', '(', ')').Any(b => b.Length >= 3 && q.Contains(b))
        ).ToList();

        if (matchedItems.Any() && !q.Contains("tất cả") && !q.Contains("toàn kho"))
        {
            sb.AppendLine($"🔍 **Kết quả tra cứu & tư vấn AI cho yêu cầu của bạn ({matchedItems.Count} mã khớp):**");
            foreach (var it in matchedItems)
            {
                var supplier = MatchSupplierName(it, suppliers);
                sb.AppendLine($"• **{it.Code} ({it.Id})** — {it.Name}");
                sb.AppendLine($"  - Vị trí: `{it.Location}` ({it.Zone}) | Dòng xe: {it.CarModel}");
                sb.AppendLine($"  - Tồn kho: **{it.Qty} {it.Unit}** (Min: {it.MinQty}) | Giá vốn: {FormatVnd(it.CostPrice)} | Trạng thái: **{it.StockStatusLabel}**");
                if (it.Qty <= it.MinQty)
                {
                    var rec = Math.Max(5, (it.MinQty * 2) - it.Qty);
                    sb.AppendLine($"  - 💡 *Tư vấn AI:* Cần **nhập bổ sung +{rec} {it.Unit}** từ **{supplier}** (dự kiến {FormatVnd(rec * it.CostPrice)}).");
                }
                else if (it.MinQty > 0 && it.Qty >= it.MinQty * 3)
                {
                    sb.AppendLine($"  - 💡 *Tư vấn AI:* Tồn kho đang cao ({it.Qty}/{it.MinQty}), chưa cần nhập thêm, ưu tiên điều phối xuất xưởng/đại lý.");
                }
                else
                {
                    sb.AppendLine($"  - ✅ *Tư vấn AI:* Mức tồn đang an toàn, sẵn sàng đáp ứng lệnh xuất kho.");
                }
            }
            return sb.ToString().Trim();
        }

        if (q.Contains("nhập") || q.Contains("đặt hàng") || q.Contains("ngân sách") || q.Contains("bổ sung") || q.Contains("mua"))
        {
            if (!analysis.ReorderRecommendations.Any())
            {
                return "✅ **Tư vấn nhập kho:** Hiện tại toàn bộ vật tư đều vượt ngưỡng an toàn, chưa phát sinh yêu cầu nhập gấp.";
            }

            sb.AppendLine($"📦 **Kế Hoạch Tư Vấn Nhập Kho AI ({analysis.ReorderRecommendations.Count} mã ưu tiên):**");
            foreach (var r in analysis.ReorderRecommendations)
            {
                sb.AppendLine($"• **[{r.Priority}] {r.ProductCode}** — {r.ProductName}");
                sb.AppendLine($"  - Tồn: {r.CurrentQty}/{r.MinQty} {r.Unit} → Đề xuất nhập **+{r.RecommendedImportQty} {r.Unit}** ({FormatVnd(r.EstimatedBudget)})");
                sb.AppendLine($"  - NCC gợi ý: **{r.SuggestedSupplier}**");
            }
            sb.AppendLine($"\n💰 **Tổng ngân sách nhập dự kiến:** **{FormatVnd(analysis.TotalEstimatedImportBudget)}**");
            sb.AppendLine("👉 Bạn có thể bấm nút **+ Nhập AI** ở bảng Kế hoạch để mở phiếu nhập điền sẵn thông tin.");
            return sb.ToString().Trim();
        }

        if (q.Contains("cảnh báo") || q.Contains("hết hàng") || q.Contains("sắp hết") || q.Contains("nguy cơ") || q.Contains("định mức"))
        {
            sb.AppendLine($"🚨 **Báo Cáo Cảnh Báo AI Thời Gian Thực:**");
            sb.AppendLine($"- Khẩn cấp (Hết hàng): **{analysis.CriticalAlertCount}** | Cảnh báo (Dưới Min): **{analysis.WarningAlertCount}** | Tối ưu tồn: **{analysis.InfoAlertCount}**\n");
            foreach (var a in analysis.Alerts.Take(6))
            {
                var icon = a.Severity == "CRITICAL" ? "🔴" : (a.Severity == "WARNING" ? "🟠" : "🔵");
                sb.AppendLine($"{icon} **{a.Category} — {a.Title}**");
                sb.AppendLine($"   {a.Description}");
                sb.AppendLine($"   💡 {a.Recommendation}");
            }
            return sb.ToString().Trim();
        }

        if (q.Contains("xuất") || q.Contains("vốn") || q.Contains("đọng") || q.Contains("tồn cao") || q.Contains("bán chạy") || q.Contains("luân chuyển"))
        {
            sb.AppendLine("📊 **Phân Tích Xuất Kho & Tối Ưu Vốn Tồn:**");
            var topValue = items.OrderByDescending(i => i.TotalValue).Take(3).ToList();
            sb.AppendLine("• **Top 3 mã chiếm giá trị vốn kho lớn nhất:**");
            foreach (var it in topValue)
            {
                sb.AppendLine($"  - `{it.Code}` {it.Name}: **{FormatVnd(it.TotalValue)}** ({it.Qty} {it.Unit})");
            }

            var outTx = recentTx.Where(t => t.Type == "OUT").Take(4).ToList();
            if (outTx.Any())
            {
                sb.AppendLine("\n• **Hoạt động xuất kho gần nhất:**");
                foreach (var tx in outTx)
                {
                    sb.AppendLine($"  - `{tx.Id}`: Xuất **-{tx.Qty} {tx.Unit}** `{tx.ProductCode}` cho *{tx.Partner}* ({tx.Time})");
                }
            }

            var overstock = analysis.OutboundInsights.Where(x => x.AdviceType.Contains("Tồn cao")).ToList();
            if (overstock.Any())
            {
                sb.AppendLine("\n💡 **Khuyến nghị điều phối xuất:**");
                foreach (var ov in overstock)
                {
                    sb.AppendLine($"  - `{ov.ProductCode}` đang tồn {ov.CurrentQty} {ov.Unit} (Min {ov.MinQty}): {ov.AdviceNote}");
                }
            }
            return sb.ToString().Trim();
        }

        if (q.Contains("nhà cung cấp") || q.Contains("ncc") || q.Contains("hãng") || q.Contains("đối tác"))
        {
            sb.AppendLine($"🚚 **Danh Sách Đối Tác Cung Ứng ({suppliers.Count} NCC trong SQL Server):**");
            foreach (var s in suppliers)
            {
                sb.AppendLine($"• **{s.Code} — {s.Name}** ({s.Origin}) | Nhóm: {s.ProductGroup} | Hotline: `{s.Phone}`");
            }
            return sb.ToString().Trim();
        }

        sb.AppendLine($"🤖 **Tổng Quan Sức Khỏe Kho 3H AUTO (AI Score: {analysis.HealthScore}/100 — {analysis.HealthGrade})**");
        sb.AppendLine($"• Tổng danh mục: **{analysis.TotalSku} mã SKU** ({analysis.TotalUnits} đơn vị tồn)");
        sb.AppendLine($"• Tổng giá trị tồn kho: **{FormatVnd(analysis.TotalInventoryValue)}**");
        sb.AppendLine($"• Cảnh báo: **{analysis.CriticalAlertCount} hết hàng**, **{analysis.WarningAlertCount} dưới định mức**, **{analysis.InfoAlertCount} tồn cao cần tối ưu**");
        sb.AppendLine($"• Ngân sách nhập bổ sung dự kiến: **{FormatVnd(analysis.TotalEstimatedImportBudget)}**");
        sb.AppendLine($"\n💬 *Mẹo:* Gắn **Gemini API Key** ở nút **Cấu hình Gemini AI** để hỏi tự do mọi câu hỏi nâng cao như soạn email đặt hàng, chia đợt nhập theo ngân sách...");
        return sb.ToString().Trim();
    }

    private async Task<(string? Reply, string? Error)> TryAskGeminiAsync(
        string apiKey,
        string model,
        string question,
        List<AiChatHistoryItem>? history,
        AiAssistantViewModel analysis,
        List<InventoryItem> items,
        List<WarehouseTransaction> recentTx,
        List<Supplier> suppliers)
    {
        try
        {
            var endpoint = $"https://generativelanguage.googleapis.com/v1beta/models/{model}:generateContent?key={apiKey}";

            var sysSb = new StringBuilder();
            sysSb.AppendLine("Bạn là Trợ lý AI chuyên gia quản lý kho thiết bị và phụ tùng ô tô của hệ thống 3H AUTO WMS.");
            sysSb.AppendLine("Quy tắc trả lời:");
            sysSb.AppendLine("- Luôn trả lời bằng tiếng Việt chuyên nghiệp, súc tích, dễ đọc (dùng gạch đầu dòng, in đậm **số liệu** và `mã SKU/OEM`).");
            sysSb.AppendLine("- Chỉ sử dụng số liệu chính xác từ ảnh chụp CSDL SQL Server thời gian thực bên dưới, không bịa đặt mã hàng không có trong kho.");
            sysSb.AppendLine("- Khi tư vấn nhập/xuất, nêu rõ mã OEM, số lượng đề xuất, ước tính chi phí VNĐ và nhà cung cấp phù hợp.");
            sysSb.AppendLine();
            sysSb.AppendLine($"=== TỔNG QUAN KHO ({DateTime.Now:dd/MM/yyyy HH:mm}) ===");
            sysSb.AppendLine($"Điểm sức khỏe kho: {analysis.HealthScore}/100 ({analysis.HealthGrade}). Tổng SKU: {analysis.TotalSku}, Tổng đơn vị tồn: {analysis.TotalUnits}, Tổng giá trị tồn: {FormatVnd(analysis.TotalInventoryValue)}, Dự trù ngân sách nhập bổ sung: {FormatVnd(analysis.TotalEstimatedImportBudget)}.");
            sysSb.AppendLine("=== DANH MỤC TỒN KHO (BẢNG Inventory) ===");
            foreach (var i in items)
            {
                sysSb.AppendLine($"- {i.Id} | OEM:{i.Code} | {i.Name} | Nhóm:{i.Category} | Hãng:{i.Brand} | Xe:{i.CarModel} | Vị trí:{i.Location} ({i.Zone}) | Tồn:{i.Qty}/{i.MinQty} {i.Unit} | Giá vốn:{i.CostPrice:0} VND | Trạng thái:{i.StockStatusLabel}");
            }
            sysSb.AppendLine("=== GIAO DỊCH NHẬP/XUẤT GẦN ĐÂY (BẢNG Transactions) ===");
            foreach (var t in recentTx)
            {
                sysSb.AppendLine($"- {t.Id} | {t.Type} | OEM:{t.ProductCode} | {t.ProductName} | SL:{t.Qty} {t.Unit} | Đối tác:{t.Partner} | Ghi chú:{t.Note} | Lúc:{t.Time}");
            }
            sysSb.AppendLine("=== NHÀ CUNG CẤP (BẢNG Suppliers) ===");
            foreach (var s in suppliers)
            {
                sysSb.AppendLine($"- {s.Code}: {s.Name} | Nhóm:{s.ProductGroup} | Xuất xứ:{s.Origin} | SĐT:{s.Phone} | Trạng thái:{s.Status}");
            }

            var contents = new List<object>();
            if (history != null && history.Any())
            {
                foreach (var h in history.TakeLast(8))
                {
                    if (string.IsNullOrWhiteSpace(h.Text)) continue;
                    var role = string.Equals(h.Role, "model", StringComparison.OrdinalIgnoreCase) ? "model" : "user";
                    contents.Add(new { role, parts = new[] { new { text = h.Text } } });
                }
            }
            contents.Add(new { role = "user", parts = new[] { new { text = question } } });

            var payload = new
            {
                system_instruction = new { parts = new[] { new { text = sysSb.ToString() } } },
                contents,
                generationConfig = new
                {
                    temperature = 0.4,
                    maxOutputTokens = 1024
                }
            };

            using var content = new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json");
            using var resp = await _httpClient.PostAsync(endpoint, content);
            var body = await resp.Content.ReadAsStringAsync();

            if (!resp.IsSuccessStatusCode)
            {
                var errMsg = TryExtractGeminiError(body) ?? $"HTTP {(int)resp.StatusCode}";
                return (null, errMsg);
            }

            using var doc = JsonDocument.Parse(body);
            var text = doc.RootElement
                .GetProperty("candidates")[0]
                .GetProperty("content")
                .GetProperty("parts")[0]
                .GetProperty("text")
                .GetString();

            return (text, null);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Không thể gọi Gemini API, chuyển về 3H Auto Local AI Engine.");
            return (null, ex.Message);
        }
    }
}
