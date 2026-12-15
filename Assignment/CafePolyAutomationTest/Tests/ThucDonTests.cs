using CafePolyAutomationTest.Core;
using CafePolyAutomationTest.Pages;
using NUnit.Framework;

namespace CafePolyAutomationTest.Tests
{
    [TestFixture]
    public class ThucDonTests : BaseTest
    {
        [Test]
        [Property("UseCase", "UC04 - Xem Thực đơn & Tìm kiếm")]
        [Property("TestType", "Positive")]
        [Description("Trang Thực đơn hiển thị dòng trạng thái 'Hiển thị ... món' và ô tìm kiếm món.")]
        public void TC08_ThucDon_HienThiDanhSachMonVaBoLoc()
        {
            var menuPage = new MenuPage(Driver, Wait, Config.BaseUrl);
            menuPage.Open();

            var countText = menuPage.GetMenuCountText();
            var searchDisplayed = menuPage.IsSearchBoxDisplayed();
            var dbProductCount = DatabaseHelper.GetProductCount(Config);

            var actual = (countText.Contains("Hiển thị") && countText.Contains("món") && searchDisplayed && dbProductCount > 0)
                ? $"Trang Thực đơn hiển thị '{countText}' và ô tìm kiếm món ({dbProductCount} món trong DB)."
                : $"Trạng thái='{countText}', Ô tìm kiếm={(searchDisplayed ? "Hiển thị" : "Không hiển thị")}, DB={dbProductCount} món.";
            TestContext.WriteLine($"ACTUAL: {actual}");

            Assert.That(countText, Does.Contain("Hiển thị"));
            Assert.That(countText, Does.Contain("món"));
            Assert.That(searchDisplayed, Is.True);
            Assert.That(dbProductCount, Is.GreaterThan(0));
        }

        [Test]
        [Property("UseCase", "UC02 - Điều hướng Website")]
        [Property("TestType", "Positive")]
        [Description("Chuyển sang trang Địa chỉ quán (URL chứa '/Home/Location') và hiển thị địa chỉ '137 Nguyễn Thị Thập'.")]
        public void TC09_DieuHuong_XemDiaChiQuanVaBanDo()
        {
            var homePage = new HomePage(Driver, Wait, Config.BaseUrl);
            homePage.ClickLocationNav();

            var url = homePage.CurrentUrl;
            var hasAddress = homePage.GetBodyText().Contains("137 Nguyễn Thị Thập");

            var actual = (url.Contains("/Home/Location") && hasAddress)
                ? $"Đã chuyển sang trang Địa chỉ quán ('{url}') và hiển thị địa chỉ '137 Nguyễn Thị Thập'."
                : $"URL='{url}', Hiển thị địa chỉ '137 Nguyễn Thị Thập'={hasAddress}.";
            TestContext.WriteLine($"ACTUAL: {actual}");

            Assert.That(url, Does.Contain("/Home/Location"));
            Assert.That(hasAddress, Is.True);
        }

        [Test]
        [Property("UseCase", "UC05 - Giỏ hàng & Kiểm soát truy cập")]
        [Property("TestType", "Negative")]
        [Description("Khi chưa đăng nhập, nhấn giỏ hàng sẽ chuyển hướng về trang Đăng nhập hoặc hiển thị hộp thoại Đăng nhập.")]
        public void TC10_GioHang_ChuaDangNhap_ChuyenHuongVeTrangLogin()
        {
            var menuPage = new MenuPage(Driver, Wait, Config.BaseUrl);
            menuPage.Open();
            menuPage.ClickHeaderCartButton();

            var redirectedOrModal = menuPage.WaitForLoginRedirectOrModal();
            var actual = redirectedOrModal
                ? $"Đã chuyển hướng về trang Đăng nhập hoặc hiển thị hộp thoại Đăng nhập (URL: '{menuPage.CurrentUrl}')."
                : $"Không chuyển hướng hoặc hiển thị hộp thoại Đăng nhập (URL: '{menuPage.CurrentUrl}').";
            TestContext.WriteLine($"ACTUAL: {actual}");

            Assert.That(redirectedOrModal, Is.True);
        }
    }
}
