using System.Data;
using System.Data.Common;

namespace CafePoly.Assistant;

/// <summary>
/// Đọc món từ SQL Server bằng ADO.NET. Chỉ cần SỬA các hằng số ở đầu class cho đúng
/// tên bảng/cột trong CSDL của nhóm (xem README_Bao.md, bước 2).
/// </summary>
public class SqlAssistantData : IAssistantData
{
    // ===================== TODO: ĐỔI THEO CSDL THẬT =====================
    private const string MenuTable = "dbo.drinks";   // bảng đồ uống/món ăn
    private const string MenuNameCol = "name";       // cột tên món
    private const string MenuPriceCol = "price";     // cột giá (VND)
    private const string MenuActiveCond = "active = 1"; // chỉ lấy món đang bán
    // ====================================================================

    private readonly Func<DbConnection> _connectionFactory;

    public SqlAssistantData(Func<DbConnection> connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<IReadOnlyList<MenuItemInfo>> GetMenuAsync(CancellationToken ct)
    {
        var sql = $@"SELECT TOP (60) {MenuNameCol}, {MenuPriceCol}
                     FROM {MenuTable}
                     WHERE {MenuActiveCond}
                     ORDER BY {MenuNameCol}";

        await using var conn = _connectionFactory();
        await conn.OpenAsync(ct);
        await using var cmd = conn.CreateCommand();
        cmd.CommandText = sql;

        var result = new List<MenuItemInfo>();
        await using var reader = await cmd.ExecuteReaderAsync(ct);
        while (await reader.ReadAsync(ct))
        {
            result.Add(new MenuItemInfo(reader.GetString(0), Convert.ToDecimal(reader.GetValue(1))));
        }
        return result;
    }
}
