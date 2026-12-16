using CafePolyAutomationTest.Core;
using CafePolyAutomationTest.Pages;
using NUnit.Framework;

namespace CafePolyAutomationTest.Tests
{
    [TestFixture]
    public class TrangChuTests : BaseTest
    {
        [Test]
        [Property("UseCase", "UC05 - Tạo phiếu POS / Đặt món online")]
        [Property("TestType", "Positive")]
        [Description("Mở trang chủ thành công, URL chứa 'cafepoly.runasp.net' và tiêu đề trang chứa 'Cafe Nhóm 6'.")]
        public void TC01_MoTrangChu_ThanhCong()
        {
            var homePage = new HomePage(Driver, Wait, Config.BaseUrl);
            var url = homePage.CurrentUrl;
            var title = homePage.PageTitle;
            var dbName = DatabaseHelper.VerifyDatabaseConnection(Config);

            var titleBrandCount = System.Text.RegularExpressions.Regex.Matches(title, "Cafe Nhóm 6").Count;
            var actual = titleBrandCount == 1
                ? $"Mở trang chủ thành công (URL: '{url}', tiêu đề: '{title}', DB: '{dbName}')."
                : $"Lỗi tiêu đề SEO: '<title>' lặp cụm 'Cafe Nhóm 6' {titleBrandCount} lần ('{title}').";
            TestContext.WriteLine($"ACTUAL: {actual}");

            Assert.That(url, Does.Contain("cafepoly.runasp.net"));
            Assert.That(title, Does.Contain("Cafe Nhóm 6"));
            Assert.That(dbName, Is.EqualTo("db85539"));
            Assert.That(titleBrandCount, Is.EqualTo(1), $"Tiêu đề trang chủ bị lặp tên thương hiệu 'Cafe Nhóm 6' {titleBrandCount} lần: '{title}'.");
        }

        [Test]
        [Property("UseCase", "UC05 - Tạo phiếu POS / Đặt món online")]
        [Property("TestType", "Positive")]
        [Description("Hiển thị cả hai nút 'Xem thực đơn' và 'Đặt bàn trước'.")]
        public void TC02_TrangChu_HienThiNutKhamPhaThucDonVaDatBan()
        {
            var homePage = new HomePage(Driver, Wait, Config.BaseUrl);
            var menuVisible = homePage.IsExploreMenuButtonDisplayed();
            var bookVisible = homePage.IsBookTableButtonDisplayed();

            var actual = (menuVisible && bookVisible)
                ? "Hiển thị cả hai nút 'Xem thực đơn' và 'Đặt bàn trước'."
                : $"Nút 'Xem thực đơn': {(menuVisible ? "Hiển thị" : "Không hiển thị")}; Nút 'Đặt bàn trước': {(bookVisible ? "Hiển thị" : "Không hiển thị")}.";
            TestContext.WriteLine($"ACTUAL: {actual}");

            Assert.That(menuVisible, Is.True);
            Assert.That(bookVisible, Is.True);
        }

        [Test]
        [Property("UseCase", "UC05 - Tạo phiếu POS / Đặt món online")]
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
        [Property("UseCase", "UC09 - Quản lý đặt bàn trước")]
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
