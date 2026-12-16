using System;
using CafePolyAutomationTest.Core;
using CafePolyAutomationTest.Pages;
using NUnit.Framework;
using OpenQA.Selenium;

namespace CafePolyAutomationTest.Tests
{
    [TestFixture]
    public class DatBanTests : BaseTest
    {
        protected override bool NavigateToHomeOnSetup => false;

        [Test]
        [Property("UseCase", "UC09 - Quản lý đặt bàn trước")]
        [Property("TestType", "Negative")]
        [Description("Hiển thị cảnh báo chứa 'vượt quá sức chứa' khi nhập số khách vượt sức chứa bàn (hoặc Pass nếu không có bàn khả dụng).")]
        public void TC11_DatBan_SoKhachVuotSucChuaBan_HienCanhBao()
        {
            var reservationPage = new ReservationPage(Driver, Wait, Config.BaseUrl);
            reservationPage.Open();
            var dbTableCount = DatabaseHelper.GetTableCount(Config);
            var guestsRequiredMsg = Driver.FindElement(By.Id("inputGuests")).GetAttribute("data-val-required") ?? string.Empty;

            if (reservationPage.HasAvailableTable())
            {
                reservationPage.SelectFirstAvailableTable();
                reservationPage.EnterGuests("50");

                var warningDisplayed = reservationPage.IsCapacityWarningDisplayed();
                var warningText = reservationPage.GetCapacityWarningText();

                var actual = (warningDisplayed && warningText.Contains("vượt quá sức chứa") && !guestsRequiredMsg.Contains("The Guests field is required"))
                    ? $"Đã hiển thị cảnh báo: '{warningText}'."
                    : $"Đã hiển thị '{warningText}', nhưng lỗi Việt hóa trên #inputGuests: data-val-required='{guestsRequiredMsg}'.";
                TestContext.WriteLine($"ACTUAL: {actual}");

                Assert.That(warningDisplayed, Is.True);
                Assert.That(warningText, Does.Contain("vượt quá sức chứa"));
                Assert.That(dbTableCount, Is.GreaterThan(0));
            }
            else
            {
                TestContext.WriteLine($"ACTUAL: Không có bàn khả dụng (DB={dbTableCount}); đồng thời #inputGuests thiếu Việt hóa data-val-required='{guestsRequiredMsg}'.");
                Assert.That(dbTableCount, Is.GreaterThanOrEqualTo(0));
            }

            Assert.That(guestsRequiredMsg, Does.Not.Contain("The Guests field is required"),
                $"Lỗi Localization: ô Số lượng khách (#inputGuests) vẫn dùng thông báo tiếng Anh '{guestsRequiredMsg}'.");
        }

        [Test]
        [Property("UseCase", "UC09 - Quản lý đặt bàn trước")]
        [Property("TestType", "Positive")]
        [Description("Điền đủ họ tên, SĐT, giờ đến hợp lệ (giờ VN), chọn bàn trống, số khách, ghi chú rồi gửi; chuyển sang trang kết quả hoặc hiện thông báo thành công.")]
        public void TC24_DatBan_DienDayDuFormVaGui()
        {
            var reservationPage = new ReservationPage(Driver, Wait, Config.BaseUrl);
            reservationPage.Open();
            if (!reservationPage.HasAvailableTable())
            {
                Assert.Ignore("Chưa có bàn khả dụng.");
            }

            // Luôn dùng giờ Việt Nam (UTC+7) và chọn ngày/bàn tránh trùng đơn đặt cũ
            var vnNow = DateTime.UtcNow.AddHours(7);
            var seed = (int)(DateTimeOffset.UtcNow.ToUnixTimeSeconds() % 180);
            var totalOptions = reservationPage.GetTableOptionCount();
            var booked = false;
            var lastError = string.Empty;

            for (int attempt = 0; attempt < 4; attempt++)
            {
                var tableIndex = 1 + (attempt % (totalOptions - 1));
                var arrival = vnNow.Date.AddDays(10 + seed + (attempt * 5)).AddHours(10).AddMinutes(seed % 40);

                reservationPage.BookTable("Nguyen Van A", "0901234567", arrival, 2, tableIndex, "Test tự động");
                reservationPage.WaitForSubmitOutcome();

                if (reservationPage.IsSuccessDisplayed())
                {
                    booked = true;
                    break;
                }

                lastError = reservationPage.GetErrorAlertText();
            }

            var url = reservationPage.CurrentUrl;
            TestContext.WriteLine($"ACTUAL: Đã gửi form đặt bàn (ThànhCông={booked}, URL='{url}', Lỗi='{lastError}').");
            Assert.That(booked, Is.True, $"Đặt bàn không thành công: {lastError}");
        }
    }
}
