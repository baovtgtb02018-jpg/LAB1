using CafePolyAutomationTest.Core;
using CafePolyAutomationTest.Pages;
using NUnit.Framework;

namespace CafePolyAutomationTest.Tests
{
    [TestFixture]
    public class TrangChuTests : BaseTest
    {
        [Test]
        [Property("UseCase", "UC01 - Xem Trang chủ")]
        [Property("TestType", "Positive")]
        [Description("Mở trang chủ thành công, URL chứa 'cafepoly.runasp.net' và tiêu đề trang chứa 'CafePoly - Trang chủ'.")]
        public void TC01_MoTrangChu_ThanhCong()
        {
            var homePage = new HomePage(Driver, Wait, Config.BaseUrl);
            var url = homePage.CurrentUrl;
            var title = homePage.PageTitle;
            var dbName = DatabaseHelper.VerifyDatabaseConnection(Config);

            var actual = (url.Contains("cafepoly.runasp.net") && title.Contains("CafePoly - Trang chủ"))
                ? $"Mở trang chủ thành công (URL: '{url}', tiêu đề: '{title}', DB: '{dbName}')."
                : $"URL là '{url}', nhưng tiêu đề trang thực tế là '{title}' (không chứa 'CafePoly - Trang chủ').";
            TestContext.WriteLine($"ACTUAL: {actual}");

            Assert.That(url, Does.Contain("cafepoly.runasp.net"));
            Assert.That(title, Does.Contain("CafePoly - Trang chủ"));
            Assert.That(dbName, Is.EqualTo("db85539"));
        }

        [Test]
        [Property("UseCase", "UC01 - Xem Trang chủ")]
        [Property("TestType", "Positive")]
        [Description("Hiển thị cả hai nút 'Khám Phá Thực Đơn' và 'Đặt Bàn Giữ Chỗ'.")]
        public void TC02_TrangChu_HienThiNutKhamPhaThucDonVaDatBan()
        {
            var homePage = new HomePage(Driver, Wait, Config.BaseUrl);
            var menuVisible = homePage.IsExploreMenuButtonDisplayed();
            var bookVisible = homePage.IsBookTableButtonDisplayed();

            var actual = (menuVisible && bookVisible)
                ? "Hiển thị cả hai nút 'Khám Phá Thực Đơn' và 'Đặt Bàn Giữ Chỗ'."
                : $"Nút 'Khám Phá Thực Đơn': {(menuVisible ? "Hiển thị" : "Không hiển thị")}; Nút 'Đặt Bàn Giữ Chỗ': {(bookVisible ? "Hiển thị" : "Không hiển thị")}.";
            TestContext.WriteLine($"ACTUAL: {actual}");

            Assert.That(menuVisible, Is.True);
            Assert.That(bookVisible, Is.True);
        }

        [Test]
        [Property("UseCase", "UC02 - Điều hướng Website")]
        [Property("TestType", "Positive")]
        [Description("Chuyển sang trang Thực đơn (URL chứa '/CustomerOrder/Menu' và tiêu đề chứa 'Thực Đơn').")]
        public void TC03_DieuHuong_ChuyenSangTrangThucDon()
        {
            var homePage = new HomePage(Driver, Wait, Config.BaseUrl);
            homePage.ClickMenuNav();

            var url = homePage.CurrentUrl;
            var title = homePage.PageTitle;

            TestContext.WriteLine($"ACTUAL: Đã chuyển sang trang Thực đơn (URL: '{url}', tiêu đề: '{title}').");
            Assert.That(url, Does.Contain("/CustomerOrder/Menu"));
            Assert.That(title, Does.Contain("Thực Đơn"));
        }

        [Test]
        [Property("UseCase", "UC02 - Điều hướng Website")]
        [Property("TestType", "Positive")]
        [Description("Chuyển sang trang Đặt bàn (URL chứa '/Reservation/Book' và tiêu đề chứa 'Đặt bàn trước').")]
        public void TC04_DieuHuong_ChuyenSangTrangDatBan()
        {
            var homePage = new HomePage(Driver, Wait, Config.BaseUrl);
            homePage.ClickBookNav();

            var url = homePage.CurrentUrl;
            var title = homePage.PageTitle;

            TestContext.WriteLine($"ACTUAL: Đã chuyển sang trang Đặt bàn (URL: '{url}', tiêu đề: '{title}').");
            Assert.That(url, Does.Contain("/Reservation/Book"));
            Assert.That(title, Does.Contain("Đặt bàn trước"));
        }
    }
}
