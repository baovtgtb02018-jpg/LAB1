using CafePoly.Assistant;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;

namespace CafePoly.Controllers;

public class SuggestRequest
{
    public string Gu { get; set; } = "";
}

public class AssistantController : Controller
{
    private const int MaxRequestsPerMinute = 20; // giới hạn mỗi IP, tránh tốn tiền API

    private readonly IGoiYService _goiY;
    private readonly IMemoryCache _cache;
    private readonly ILogger<AssistantController> _logger;

    public AssistantController(IGoiYService goiY, IMemoryCache cache, ILogger<AssistantController> logger)
    {
        _goiY = goiY;
        _cache = cache;
        _logger = logger;
    }

    [HttpPost]
    [IgnoreAntiforgeryToken]
    public async Task<IActionResult> Suggest([FromBody] SuggestRequest request, CancellationToken ct)
    {
        if (IsRateLimited())
            return StatusCode(429, new { message = "Bạn bấm hơi nhanh, vui lòng thử lại sau một phút.", items = Array.Empty<object>() });

        if (!GoiYService.IsValidGu(request?.Gu))
            return BadRequest(new { message = "Gu không hợp lệ.", items = Array.Empty<object>() });

        try
        {
            var result = await _goiY.SuggestAsync(request!.Gu, ct);
            return Json(new
            {
                source = result.Source,
                items = result.Items.Select(i => new { name = i.Name, price = i.Price })
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Gợi ý món lỗi");
            return StatusCode(500, new { message = "Chưa gợi ý được lúc này, bạn thử lại sau nhé.", items = Array.Empty<object>() });
        }
    }

    private bool IsRateLimited()
    {
        var key = "assistant-rate-" + (HttpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown");
        var count = _cache.GetOrCreate(key, e =>
        {
            e.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(1);
            return new int[1];
        })!;
        return Interlocked.Increment(ref count[0]) > MaxRequestsPerMinute;
    }
}
