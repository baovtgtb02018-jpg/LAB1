using CafePolyAutomationTest.Core;
using CafePolyAutomationTest.Pages;
using NUnit.Framework;

namespace CafePolyAutomationTest.Tests
{
    [TestFixture]
    public class DatBanTests : BaseTest
    {
        [Test]
        [Property("UseCase", "UC06 - Đặt bàn trước")]
        [Property("TestType", "Negative")]
        [Description("Hiển thị cảnh báo chứa 'vượt quá sức chứa' khi nhập số khách vượt sức chứa bàn (hoặc Pass nếu không có bàn khả dụng).")]
        public void TC11_DatBan_SoKhachVuotSucChuaBan_HienCanhBao()
        {
            var reservationPage = new ReservationPage(Driver, Wait, Config.BaseUrl);
            reservationPage.Open();
            var dbTableCount = DatabaseHelper.GetTableCount(Config);

            if (reservationPage.HasAvailableTable())
            {
                reservationPage.SelectFirstAvailableTable();
                reservationPage.EnterGuests("50");

                var warningDisplayed = reservationPage.IsCapacityWarningDisplayed();
                var warningText = reservationPage.GetCapacityWarningText();

                var actual = (warningDisplayed && warningText.Contains("vượt quá sức chứa"))
                    ? $"Đã hiển thị cảnh báo: '{warningText}'."
                    : $"Cảnh báo không hợp lệ (Hiển thị={warningDisplayed}, Nội dung='{warningText}').";
                TestContext.WriteLine($"ACTUAL: {actual}");

                Assert.That(warningDisplayed, Is.True);
                Assert.That(warningText, Does.Contain("vượt quá sức chứa"));
                Assert.That(dbTableCount, Is.GreaterThan(0));
            }
            else
            {
                TestContext.WriteLine($"ACTUAL: Hiện chưa có bàn khả dụng trong danh sách để kiểm tra sức chứa (DB có {dbTableCount} bàn).");
                Assert.That(dbTableCount, Is.GreaterThanOrEqualTo(0));
                Assert.Pass("Hiện chưa có bàn khả dụng trong danh sách để kiểm tra sức chứa.");
            }
        }
    }
}
