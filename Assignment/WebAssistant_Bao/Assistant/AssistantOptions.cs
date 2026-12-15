namespace CafePoly.Assistant;

/// <summary>Cấu hình trợ lý AI, đọc từ mục "Assistant" trong appsettings.</summary>
public class AssistantOptions
{
    /// <summary>API key. KHÔNG ghi vào file đưa lên GitHub (xem README_Bao.md).</summary>
    public string ApiKey { get; set; } = "";

    /// <summary>Tên mô hình AI. Kiểm tra tên mới nhất tại https://docs.claude.com.</summary>
    public string Model { get; set; } = "claude-sonnet-5-5";

    public int MaxTokens { get; set; } = 300;

    /// <summary>Giây tối đa chờ AI; quá hạn thì dùng gợi ý dự phòng.</summary>
    public int TimeoutSeconds { get; set; } = 20;
}
