using System;
using CafePolyAutomationTest.Config;
using Microsoft.Data.SqlClient;
using NUnit.Framework;

namespace CafePolyAutomationTest.Core
{
    /// <summary>
    /// Helper truy vấn SQL Server chỉ đọc (SELECT) phục vụ đối chiếu dữ liệu kiểm thử.
    /// Thứ tự ưu tiên chuỗi kết nối: biến môi trường CAFE_CONNECTION_STRING -> TestConfig (.runsettings/appsettings).
    /// </summary>
    public static class DatabaseHelper
    {
        private static string? _cachedStatus;
        private static readonly object Sync = new();

        public static string ResolveConnectionString(TestConfig config)
        {
            var env = Environment.GetEnvironmentVariable("CAFE_CONNECTION_STRING");
            return !string.IsNullOrWhiteSpace(env) ? env : config.ConnectionString;
        }

        public static bool IsPlaceholder(string? connectionString)
        {
            return string.IsNullOrWhiteSpace(connectionString)
                   || connectionString.Contains("YOUR_", StringComparison.OrdinalIgnoreCase);
        }

        public static bool IsConfigured(TestConfig config) => !IsPlaceholder(ResolveConnectionString(config));

        /// <summary>Đọc danh sách tên món từ SQL Server (bảng DbMenuTable / cột DbMenuNameColumn).</summary>
        public static List<string> GetMenuNames(TestConfig config)
        {
            var table = TestContext.Parameters.Get("DbMenuTable") ?? "drinks";
            var column = TestContext.Parameters.Get("DbMenuNameColumn") ?? "name";
            using var conn = OpenConnection(config);
            var sql = $"SELECT [{column.Replace("]", "")}] FROM [{table.Replace("]", "")}]";
            using var cmd = new SqlCommand(sql, conn) { CommandTimeout = 10 };
            var names = new List<string>();
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                if (!reader.IsDBNull(0)) names.Add(reader.GetString(0).Trim());
            }
            return names;
        }

        private static SqlConnection OpenConnection(TestConfig config)
        {
            var connStr = ResolveConnectionString(config);
            if (IsPlaceholder(connStr))
            {
                throw new InvalidOperationException("ConnectionString chưa được cấu hình (đang là placeholder).");
            }

            var builder = new SqlConnectionStringBuilder(connStr)
            {
                ConnectTimeout = 15
            };
            var conn = new SqlConnection(builder.ConnectionString);
            conn.Open();
            return conn;
        }

        /// <summary>Kiểm tra kết nối và trả về tên Database hiện tại (SELECT DB_NAME()).</summary>
        public static string VerifyDatabaseConnection(TestConfig config)
        {
            using var conn = OpenConnection(config);
            using var cmd = new SqlCommand("SELECT DB_NAME()", conn) { CommandTimeout = 10 };
            return cmd.ExecuteScalar()?.ToString() ?? string.Empty;
        }

        /// <summary>Kiểm tra tài khoản tồn tại trong bảng dbo.customers hoặc dbo.users theo email.</summary>
        public static bool UserExistsByEmail(TestConfig config, string email)
        {
            using var conn = OpenConnection(config);
            const string sql = @"
                SELECT CASE
                    WHEN EXISTS (SELECT 1 FROM dbo.customers WHERE email = @email)
                      OR EXISTS (SELECT 1 FROM dbo.users WHERE email = @email)
                    THEN 1 ELSE 0
                END";
            using var cmd = new SqlCommand(sql, conn) { CommandTimeout = 10 };
            cmd.Parameters.AddWithValue("@email", email);
            return Convert.ToInt32(cmd.ExecuteScalar()) == 1;
        }

        /// <summary>Đếm số món đang hoạt động trong bảng dbo.drinks.</summary>
        public static int GetProductCount(TestConfig config)
        {
            using var conn = OpenConnection(config);
            const string sql = "SELECT COUNT(*) FROM dbo.drinks WHERE active = 1";
            using var cmd = new SqlCommand(sql, conn) { CommandTimeout = 10 };
            return Convert.ToInt32(cmd.ExecuteScalar());
        }

        /// <summary>Đếm tổng số bàn trong bảng dbo.dining_tables.</summary>
        public static int GetTableCount(TestConfig config)
        {
            using var conn = OpenConnection(config);
            const string sql = "SELECT COUNT(*) FROM dbo.dining_tables";
            using var cmd = new SqlCommand(sql, conn) { CommandTimeout = 10 };
            return Convert.ToInt32(cmd.ExecuteScalar());
        }

        private static readonly HashSet<string> AllowedTables = new(StringComparer.OrdinalIgnoreCase)
        {
            "categories", "drinks", "dining_tables", "reservations", "users",
            "customers", "bills", "ingredients", "recipes", "suppliers",
            "equipments", "promotions", "reviews", "shifts", "payrolls"
        };

        /// <summary>Đếm số bản ghi từ bảng hợp lệ trong danh sách cho phép để đối chiếu dữ liệu UI.</summary>
        public static int GetRowCount(TestConfig config, string tableName)
        {
            if (!AllowedTables.Contains(tableName))
                throw new ArgumentException($"Bảng '{tableName}' không nằm trong danh sách cho phép.", nameof(tableName));

            using var conn = OpenConnection(config);
            using var cmd = new SqlCommand($"SELECT COUNT(*) FROM dbo.[{tableName}]", conn) { CommandTimeout = 10 };
            return Convert.ToInt32(cmd.ExecuteScalar());
        }

        /// <summary>Ghi trạng thái kết nối DB vào TestContext trong Setup mà không làm crash UI test nếu mạng chặn SQL.</summary>
        public static void LogDatabaseStatus(TestConfig config, string? userEmail)
        {
            string status;
            lock (Sync)
            {
                _cachedStatus ??= BuildStatus(config, userEmail);
                status = _cachedStatus;
            }
            TestContext.WriteLine(status);
        }

        private static string BuildStatus(TestConfig config, string? userEmail)
        {
            var connStr = ResolveConnectionString(config);
            if (IsPlaceholder(connStr))
            {
                return "DB: CANH BAO - ConnectionString chua duoc dien (placeholder). Bo qua kiem tra SQL Server.";
            }

            try
            {
                var dbName = VerifyDatabaseConnection(config);
                var result = $"DB: Ket noi SQL Server thanh cong (Database={dbName}).";

                if (!string.IsNullOrWhiteSpace(userEmail))
                {
                    var exists = UserExistsByEmail(config, userEmail);
                    result += $" Tai khoan '{userEmail}' ton tai trong DB: {exists}.";
                }
                return result;
            }
            catch (Exception ex)
            {
                return $"DB: CANH BAO - Khong ket noi duoc SQL Server ({ex.GetType().Name}: {ex.Message}).";
            }
        }
    }
}
