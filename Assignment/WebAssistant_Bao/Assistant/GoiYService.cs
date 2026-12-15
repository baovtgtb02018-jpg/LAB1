using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;

namespace CafePoly.Assistant;

public record SuggestionResult(IReadOnlyList<MenuItemInfo> Items, string Source);

public interface IGoiYService
{
    Task<SuggestionResult> SuggestAsync(string gu, CancellationToken ct);
}

/// <summary>
/// Gợi ý 2-3 món theo "gu". AI chỉ được CHỌN trong danh sách món lấy từ SQL Server,
/// server kiểm tra tên trả về có thật trong danh sách (không để AI bịa món).
/// Nếu AI lỗi, hết giờ hoặc trả sai thì dùng gợi ý dự phòng theo từ khóa, nên demo không bao giờ trống.
/// </summary>
public class GoiYService : IGoiYService
{
    private const string ApiUrl = "https://api.anthropic.com/v1/messages";

    // Khóa gu (gửi từ trình duyệt) -> mô tả cho AI và từ khóa dự phòng.
    private static readonly Dictionary<string, (string Mota, string[] TuKhoa)> Gus = new()
    {
        ["tinhtao"] = ("Khách cần tỉnh táo để chạy deadline: ưu tiên đồ uống nhiều caffeine, đậm, ít ngọt.",
            new[] { "cà phê đen", "phin", "espresso", "cappuccino", "macchiato", "cà phê sữa", "cà phê muối" }),
        ["giainhiet"] = ("Khách muốn giải nhiệt thanh mát: ưu tiên đồ uống lạnh, trái cây, trà, nước ép, đá xay.",
            new[] { "trà", "nước ép", "sinh tố", "đá xay", "chanh", "dưa hấu", "freeze" }),
        ["beongay"] = ("Khách thích béo ngậy, ít đắng: ưu tiên món có sữa, kem, trứng, cốt dừa.",
            new[] { "béo", "sữa", "trứng", "cốt dừa", "bạc xỉu", "tiramisu" }),
    };

    public static bool IsValidGu(string? gu) => gu != null && Gus.ContainsKey(gu);

    private readonly HttpClient _http;
    private readonly IAssistantData _data;
    private readonly IMemoryCache _cache;
    private readonly AssistantOptions _options;
    private readonly ILogger<GoiYService> _logger;

    public GoiYService(HttpClient http, IAssistantData data, IMemoryCache cache,
        IOptions<AssistantOptions> options, ILogger<GoiYService> logger)
    {
        _http = http;
        _data = data;
        _cache = cache;
        _options = options.Value;
        _logger = logger;
    }

    public async Task<SuggestionResult> SuggestAsync(string gu, CancellationToken ct)
    {
        var menu = await GetMenuCachedAsync(ct);
        if (menu.Count == 0)
            return new SuggestionResult(Array.Empty<MenuItemInfo>(), "empty");

        try
        {
            var picked = await AskAiAsync(gu, menu, ct);
            if (picked.Count >= 2)
                return new SuggestionResult(picked, "ai");
            _logger.LogWarning("AI trả về {Count} món hợp lệ, dùng dự phòng.", picked.Count);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Gọi AI lỗi, dùng gợi ý dự phòng.");
        }
        return new SuggestionResult(Fallback(gu, menu), "fallback");
    }

    private async Task<IReadOnlyList<MenuItemInfo>> GetMenuCachedAsync(CancellationToken ct)
    {
        var menu = await _cache.GetOrCreateAsync("assistant-menu", async e =>
        {
            e.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5);
            return await _data.GetMenuAsync(ct);
        });
        return menu ?? Array.Empty<MenuItemInfo>();
    }

    private async Task<List<MenuItemInfo>> AskAiAsync(string gu, IReadOnlyList<MenuItemInfo> menu, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(_options.ApiKey))
            throw new InvalidOperationException("Chưa cấu hình Assistant:ApiKey.");

        var list = new StringBuilder();
        foreach (var m in menu) list.AppendLine($"- {m.Name} ({m.Price:N0}đ)");

        var prompt =
            $"{Gus[gu].Mota}\n\nDanh sách món của quán:\n{list}\n" +
            "Hãy chọn 2 hoặc 3 món PHÙ HỢP NHẤT, chép CHÍNH XÁC tên món từ danh sách trên. " +
            "Chỉ trả về JSON, không giải thích: {\"mon\": [\"Tên món 1\", \"Tên món 2\"]}";

        var body = new JsonObject
        {
            ["model"] = _options.Model,
            ["max_tokens"] = _options.MaxTokens,
            ["system"] = "Bạn là trợ lý gợi ý món cho quán cà phê CafePoly. Chỉ chọn món có trong danh sách được cung cấp.",
            ["messages"] = new JsonArray(new JsonObject { ["role"] = "user", ["content"] = prompt })
        };

        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(ct);
        timeout.CancelAfter(TimeSpan.FromSeconds(_options.TimeoutSeconds));

        using var req = new HttpRequestMessage(HttpMethod.Post, ApiUrl)
        {
            Content = new StringContent(body.ToJsonString(), Encoding.UTF8, "application/json")
        };
        req.Headers.Add("x-api-key", _options.ApiKey);
        req.Headers.Add("anthropic-version", "2023-06-01");

        using var resp = await _http.SendAsync(req, timeout.Token);
        var json = await resp.Content.ReadAsStringAsync(timeout.Token);
        if (!resp.IsSuccessStatusCode)
            throw new HttpRequestException($"Claude API trả về {(int)resp.StatusCode}: {json}");

        var text = ExtractText(JsonNode.Parse(json));
        return ParseAndValidate(text, menu);
    }

    private static string ExtractText(JsonNode? root)
    {
        var sb = new StringBuilder();
        if (root?["content"] is JsonArray content)
            foreach (var block in content)
                if (block?["type"]?.GetValue<string>() == "text")
                    sb.Append(block["text"]?.GetValue<string>());
        return sb.ToString();
    }

    /// <summary>Lấy JSON trong câu trả lời, chỉ giữ các tên món CÓ THẬT trong thực đơn, tối đa 3.</summary>
    internal static List<MenuItemInfo> ParseAndValidate(string text, IReadOnlyList<MenuItemInfo> menu)
    {
        var result = new List<MenuItemInfo>();
        int start = text.IndexOf('{'), end = text.LastIndexOf('}');
        if (start < 0 || end <= start) return result;

        JsonNode? node;
        try { node = JsonNode.Parse(text.Substring(start, end - start + 1)); }
        catch (JsonException) { return result; }

        if (node?["mon"] is not JsonArray names) return result;
        foreach (var n in names)
        {
            var name = n?.GetValue<string>()?.Trim();
            var found = menu.FirstOrDefault(m => string.Equals(m.Name, name, StringComparison.OrdinalIgnoreCase));
            if (found != null && result.All(r => r.Name != found.Name))
                result.Add(found);
            if (result.Count == 3) break;
        }
        return result;
    }

    internal static List<MenuItemInfo> Fallback(string gu, IReadOnlyList<MenuItemInfo> menu)
    {
        var keys = Gus[gu].TuKhoa;
        var result = menu
            .Where(m => keys.Any(k => m.Name.Contains(k, StringComparison.OrdinalIgnoreCase)))
            .Take(3)
            .ToList();
        if (result.Count < 2)
            result = menu.Take(3).ToList();
        return result;
    }
}
