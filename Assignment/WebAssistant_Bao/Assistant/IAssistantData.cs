namespace CafePoly.Assistant;

public record MenuItemInfo(string Name, decimal Price);

/// <summary>Đọc dữ liệu món từ SQL Server. Chỉ ĐỌC, không ghi.</summary>
public interface IAssistantData
{
    /// <summary>Lấy danh sách món đang bán (tối đa 60 món).</summary>
    Task<IReadOnlyList<MenuItemInfo>> GetMenuAsync(CancellationToken ct);
}
