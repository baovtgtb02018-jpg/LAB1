using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Text.RegularExpressions;
using ClosedXML.Excel;

namespace ReportGenerator
{
    public class ReportPayload
    {
        public string Title { get; set; } = "TEST CASE & KẾT QUẢ - CAFEPOLYAUTOMATIONTEST";
        public string Subtitle { get; set; } = string.Empty;
        public List<ReportRow> Rows { get; set; } = new();
    }

    public class ReportRow
    {
        public string Id { get; set; } = string.Empty;
        public string UseCase { get; set; } = string.Empty;
        public string TestType { get; set; } = string.Empty;
        public string Section { get; set; } = string.Empty;
        public string TestName { get; set; } = string.Empty;
        public string Precondition { get; set; } = string.Empty;
        public string Steps { get; set; } = string.Empty;
        public string ExpectedResult { get; set; } = string.Empty;
        public string ActualResult { get; set; } = string.Empty;
        public string TestDateTime { get; set; } = string.Empty;
        public string Outcome { get; set; } = string.Empty;
        public string Screenshot { get; set; } = string.Empty;
        public string ErrorMessage { get; set; } = string.Empty;
    }

    internal static class Program
    {
        public static string FormatFriendlyErrorMessage(string rawError)
        {
            if (string.IsNullOrWhiteSpace(rawError))
            {
                return string.Empty;
            }

            if (rawError.Contains("NoSuchElementException", StringComparison.OrdinalIgnoreCase) ||
                rawError.Contains("Unable to locate element", StringComparison.OrdinalIgnoreCase))
            {
                var selectorMatch = Regex.Match(rawError, "\"selector\"\\s*:\\s*\"([^\"]+)\"");
                if (!selectorMatch.Success)
                {
                    selectorMatch = Regex.Match(rawError, @"Unable to locate element:\s*([^\r\n;]+)");
                }

                var elementName = selectorMatch.Success ? selectorMatch.Groups[1].Value.Trim() : "cần kiểm tra";
                return $"Không tìm thấy nút/phần tử '{elementName}' trên trang (trang web tải chậm hoặc giao diện đã thay đổi).";
            }

            if (rawError.Contains("WebDriverTimeoutException", StringComparison.OrdinalIgnoreCase) ||
                rawError.Contains("Timed out", StringComparison.OrdinalIgnoreCase) ||
                rawError.Contains("Timeout", StringComparison.OrdinalIgnoreCase))
            {
                return "Quá thời gian chờ tải trang/phần tử (Timeout) do mạng chậm hoặc server phản hồi lâu.";
            }

            if (rawError.Contains("SqlException", StringComparison.OrdinalIgnoreCase))
            {
                return "Lỗi kết nối hoặc truy vấn cơ sở dữ liệu SQL Server.";
            }

            if (rawError.Contains("AssertionException", StringComparison.OrdinalIgnoreCase) ||
                rawError.Contains("Assert.That", StringComparison.OrdinalIgnoreCase) ||
                (rawError.Contains("Expected:", StringComparison.OrdinalIgnoreCase) &&
                 rawError.Contains("But was:", StringComparison.OrdinalIgnoreCase)))
            {
                var expMatch = Regex.Match(rawError, @"Expected:\s*(.+?)(?=\r?\n|$)");
                var wasMatch = Regex.Match(rawError, @"But was:\s*(.+?)(?=\r?\n|$)");
                if (expMatch.Success && wasMatch.Success)
                {
                    var expVal = expMatch.Groups[1].Value.Trim();
                    var wasVal = wasMatch.Groups[1].Value.Trim();
                    return $"Kết quả không khớp kỳ vọng (Mong đợi: {expVal} | Thực tế: {wasVal}).";
                }

                return "Kết quả thực tế không khớp với kết quả mong đợi.";
            }

            var cleaned = Regex.Replace(rawError, @"\(Session info:.*?\)", string.Empty, RegexOptions.Singleline).Trim();
            var firstLine = cleaned.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
            return firstLine.Length > 0 ? firstLine[0].Trim() : "Kiểm thử thất bại do lỗi không xác định.";
        }

        public static int Main(string[] args)
        {
            if (args.Length < 2)
            {
                Console.Error.WriteLine("Usage: ReportGenerator <inputJsonPath> <outputXlsxPath>");
                return 1;
            }

            var inputJsonPath = args[0];
            var outputXlsxPath = args[1];

            if (!File.Exists(inputJsonPath))
            {
                Console.Error.WriteLine($"Input JSON not found: {inputJsonPath}");
                return 1;
            }

            var payload = JsonSerializer.Deserialize<ReportPayload>(
                File.ReadAllText(inputJsonPath),
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new ReportPayload();

            var outDir = Path.GetDirectoryName(outputXlsxPath);
            if (!string.IsNullOrWhiteSpace(outDir))
            {
                Directory.CreateDirectory(outDir);
            }

            using var workbook = new XLWorkbook();
            var sheet = workbook.Worksheets.Add("KetQuaKiemThu");

            // Title row
            sheet.Cell(1, 1).Value = payload.Title;
            var titleRange = sheet.Range(1, 1, 1, 13);
            titleRange.Merge();
            titleRange.Style.Font.Bold = true;
            titleRange.Style.Font.FontSize = 14;
            titleRange.Style.Font.FontColor = XLColor.White;
            titleRange.Style.Fill.BackgroundColor = XLColor.FromHtml("#3B2314");
            titleRange.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
            sheet.Row(1).Height = 28;

            // Subtitle row
            sheet.Cell(2, 1).Value = payload.Subtitle;
            var subRange = sheet.Range(2, 1, 2, 13);
            subRange.Merge();
            subRange.Style.Font.Italic = true;
            subRange.Style.Font.FontSize = 10;
            subRange.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
            sheet.Row(2).Height = 20;

            var headers = new[]
            {
                "STT",
                "Mã Test Case",
                "Use Case",
                "Loại (Positive/Negative)",
                "Phần",
                "Tên ca kiểm thử",
                "Điều kiện trước",
                "Các bước kiểm thử",
                "Kết quả mong đợi",
                "Kết quả thực tế",
                "Ngày & Giờ test",
                "Trạng thái",
                "Ảnh chụp (PNG)"
            };

            for (int col = 1; col <= headers.Length; col++)
            {
                var cell = sheet.Cell(4, col);
                cell.Value = headers[col - 1];
                cell.Style.Font.Bold = true;
                cell.Style.Font.FontColor = XLColor.White;
                cell.Style.Fill.BackgroundColor = XLColor.FromHtml("#0F5D6D");
                cell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                cell.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
                cell.Style.Alignment.WrapText = true;
            }
            sheet.Row(4).Height = 26;

            var imageBaseDir = Path.GetDirectoryName(Path.GetFullPath(outputXlsxPath)) ?? Directory.GetCurrentDirectory();
            int row = 5;
            int stt = 1;
            foreach (var r in payload.Rows)
            {
                sheet.Cell(row, 1).Value = stt;
                sheet.Cell(row, 1).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                sheet.Cell(row, 2).Value = r.Id;
                sheet.Cell(row, 3).Value = r.UseCase;
                sheet.Cell(row, 4).Value = r.TestType;
                sheet.Cell(row, 4).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                sheet.Cell(row, 5).Value = r.Section;
                sheet.Cell(row, 6).Value = r.TestName;
                sheet.Cell(row, 7).Value = r.Precondition;
                sheet.Cell(row, 8).Value = r.Steps;
                sheet.Cell(row, 9).Value = r.ExpectedResult;
                var actualDisplay = r.ActualResult;
                if (!string.Equals(r.Outcome, "Passed", StringComparison.OrdinalIgnoreCase) &&
                    !string.IsNullOrWhiteSpace(r.ErrorMessage))
                {
                    var friendly = FormatFriendlyErrorMessage(r.ErrorMessage);
                    if (string.IsNullOrWhiteSpace(actualDisplay))
                    {
                        actualDisplay = friendly;
                    }
                    else if (!actualDisplay.Contains(friendly, StringComparison.OrdinalIgnoreCase) &&
                             (actualDisplay.Contains("Exception", StringComparison.OrdinalIgnoreCase) ||
                              actualDisplay.Contains("Assert.That", StringComparison.OrdinalIgnoreCase)))
                    {
                        actualDisplay = friendly;
                    }
                }
                sheet.Cell(row, 10).Value = actualDisplay;

                sheet.Cell(row, 11).Value = r.TestDateTime;
                sheet.Cell(row, 11).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

                var statusCell = sheet.Cell(row, 12);
                statusCell.Value = r.Outcome;
                statusCell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                statusCell.Style.Font.Bold = true;
                if (string.Equals(r.Outcome, "Passed", StringComparison.OrdinalIgnoreCase))
                {
                    statusCell.Style.Fill.BackgroundColor = XLColor.FromHtml("#C6EFCE");
                    statusCell.Style.Font.FontColor = XLColor.FromHtml("#006100");
                }
                else
                {
                    statusCell.Style.Fill.BackgroundColor = XLColor.FromHtml("#FFC7CE");
                    statusCell.Style.Font.FontColor = XLColor.FromHtml("#9C0006");
                }

                var imageCell = sheet.Cell(row, 13);
                var imagePath = string.IsNullOrWhiteSpace(r.Screenshot)
                    ? string.Empty
                    : Path.Combine(imageBaseDir, r.Screenshot.Replace('/', Path.DirectorySeparatorChar));
                if (!string.IsNullOrEmpty(imagePath) && File.Exists(imagePath))
                {
                    var picture = sheet.AddPicture(imagePath);
                    picture.MoveTo(imageCell, 4, 4);
                    picture.WithSize(180, 100);
                }
                else
                {
                    imageCell.Value = "N/A";
                }

                row++;
                stt++;
            }

            int lastRow = Math.Max(4, row - 1);
            var tableRange = sheet.Range(4, 1, lastRow, 13);
            tableRange.Style.Border.InsideBorder = XLBorderStyleValues.Thin;
            tableRange.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
            tableRange.Style.Alignment.WrapText = true;
            tableRange.Style.Alignment.Vertical = XLAlignmentVerticalValues.Top;
            tableRange.SetAutoFilter();

            var widths = new double[] { 6, 14, 24, 20, 22, 34, 28, 34, 34, 38, 20, 12, 29 };
            for (int col = 1; col <= widths.Length; col++)
            {
                sheet.Column(col).Width = widths[col - 1];
            }

            if (lastRow >= 5)
            {
                sheet.Rows(5, lastRow).AdjustToContents();
                // Đảm bảo ảnh thumbnail (180x100px) nằm lọt trong ô: ~110px = 83 points
                for (int rr = 5; rr <= lastRow; rr++)
                {
                    if (sheet.Row(rr).Height < 83)
                    {
                        sheet.Row(rr).Height = 83;
                    }
                }
            }

            workbook.SaveAs(outputXlsxPath);
            Console.WriteLine($"Xuat Excel (ClosedXML) thanh cong: {outputXlsxPath}");
            return 0;
        }
    }
}
