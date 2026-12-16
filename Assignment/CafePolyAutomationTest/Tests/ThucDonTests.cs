using System.Text.RegularExpressions;
using CafePolyAutomationTest.Core;
using CafePolyAutomationTest.Pages;
using NUnit.Framework;
using OpenQA.Selenium;

namespace CafePolyAutomationTest.Tests
{
    [TestFixture]
    public class ThucDonTests : BaseTest
    {
        protected override bool NavigateToHomeOnSetup => false;

        [Test]
        [Property("UseCase", "UC05 - Tạo phiếu POS / Đặt món online")]
        [Property("TestType", "Positive")]
        [Description("Trang Thực đơn hiển thị dòng trạng thái 'Hiển thị ... món' và ô tìm kiếm món.")]
        public void TC08_ThucDon_HienThiDanhSachMonVaBoLoc()
        {
            var menuPage = new MenuPage(Driver, Wait, Config.BaseUrl);
            menuPage.Open();

            var countText = Regex.Replace(menuPage.GetMenuCountText(), @"\s+", " ").Trim();
            var searchDisplayed = menuPage.IsSearchBoxDisplayed();
            var dbProductCount = DatabaseHelper.GetProductCount(Config);

            var hasPriceSort = Driver.FindElements(By.CssSelector("select[name*='sort' i], a[href*='sort=' i]")).Count > 0;
            var actual = (countText.Contains("Hiển thị") && countText.Contains("món") && searchDisplayed && dbProductCount > 0 && hasPriceSort)
                ? $"Trang Thực đơn hiển thị '{countText}', ô tìm kiếm món và bộ lọc sắp xếp giá ({dbProductCount} món trong DB)."
                : $"Trang Thực đơn hiển thị '{countText}' ({dbProductCount} món DB) nhưng thiếu bộ lọc sắp xếp theo giá (SortByPrice={hasPriceSort}).";
            TestContext.WriteLine($"ACTUAL: {actual}");

            Assert.That(countText, Does.Contain("Hiển thị"));
            Assert.That(countText, Does.Contain("món"));
            Assert.That(searchDisplayed, Is.True);
            Assert.That(dbProductCount, Is.GreaterThan(0));
            Assert.That(hasPriceSort, Is.True, "Trang Thực đơn cần có bộ lọc sắp xếp món theo giá (tăng/giảm) khi hiển thị nhiều món.");
        }

        [Test]
        [Property("UseCase", "UC05 - Tạo phiếu POS / Đặt món online")]
        [Property("TestType", "Positive")]
        [Description("Chuyển sang trang Địa chỉ quán (URL chứa '/Home/Location') và hiển thị địa chỉ '137 Nguyễn Thị Thập'.")]
        public void TC09_DieuHuong_XemDiaChiQuanVaBanDo()
        {
            var homePage = new HomePage(Driver, Wait, Config.BaseUrl);
            homePage.GoToPath("/");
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
        [Property("UseCase", "UC05 - Tạo phiếu POS / Đặt món online")]
        [Property("TestType", "Negative")]
        [Description("Khi chưa đăng nhập, nhấn giỏ hàng sẽ chuyển hướng về trang Đăng nhập hoặc hiển thị hộp thoại Đăng nhập.")]
        public void TC10_GioHang_ChuaDangNhap_ChuyenHuongVeTrangLogin()
        {
            var menuPage = new MenuPage(Driver, Wait, Config.BaseUrl);
            menuPage.Open();
            menuPage.ClickHeaderCartButton();

            var redirectedOrModal = menuPage.WaitForLoginRedirectOrModal();
            var isRedirectedToLoginUrl = menuPage.CurrentUrl.Contains("/Account/Login", System.StringComparison.OrdinalIgnoreCase);
            var actual = isRedirectedToLoginUrl
                ? $"Đã chuyển hướng chuẩn sang trang Đăng nhập ('{menuPage.CurrentUrl}')."
                : $"Chỉ bật hộp thoại đăng nhập, URL chưa chuyển hướng về /Account/Login?ReturnUrl=... (URL hiện tại: '{menuPage.CurrentUrl}').";
            TestContext.WriteLine($"ACTUAL: {actual}");

            Assert.That(redirectedOrModal, Is.True);
            Assert.That(menuPage.CurrentUrl, Does.Contain("/Account/Login").IgnoreCase,
                $"Chưa chuyển hướng URL về /Account/Login?ReturnUrl=... khi bấm giỏ hàng lúc chưa đăng nhập (URL hiện tại: '{menuPage.CurrentUrl}').");
        }

        [Test]
        [Property("UseCase", "UC05 - Tạo phiếu POS / Đặt món online")]
        [Property("TestType", "Positive")]
        [Description("Lọc theo danh mục (categoryId=1) thì số món hiển thị ít hơn tổng số món 'Tất cả'.")]
        public void TC25_ThucDon_LocTheoDanhMuc()
        {
            var menuPage = new MenuPage(Driver, Wait, Config.BaseUrl);
            menuPage.Open();
            var all = menuPage.GetDisplayedItemCount();

            menuPage.FilterByCategory(1);

            var filtered = menuPage.GetDisplayedItemCount();
            var actual = filtered < all
                ? $"Số món sau khi lọc danh mục ({filtered} món) ít hơn tổng số món 'Tất cả' ({all} món)."
                : $"Số món sau khi lọc ({filtered} món) không ít hơn tổng số món ({all} món).";
            TestContext.WriteLine($"ACTUAL: {actual}");
            Assert.That(filtered, Is.LessThan(all));
        }

        [Test]
        [Property("UseCase", "UC05 - Tạo phiếu POS / Đặt món online")]
        [Property("TestType", "Positive")]
        [Description("Tìm kiếm từ khóa 'cà phê' trả về ít nhất một món và không nhiều hơn tổng số món.")]
        public void TC26_ThucDon_TimKiemTheoTuKhoa()
        {
            var menuPage = new MenuPage(Driver, Wait, Config.BaseUrl);
            menuPage.Open();
            var all = menuPage.GetDisplayedItemCount();

            menuPage.Search("cà phê");

            var found = menuPage.GetDisplayedItemCount();
            var hasItems = menuPage.HasItems();
            var actual = (hasItems && found <= all)
                ? $"Tìm kiếm 'cà phê' trả về {found} món (tổng {all} món)."
                : $"Tìm kiếm 'cà phê' không hợp lệ (Tìm thấy={found}, Tổng={all}).";
            TestContext.WriteLine($"ACTUAL: {actual}");
            Assert.That(found, Is.LessThanOrEqualTo(all));
            Assert.That(hasItems, Is.True);
        }
    }
}
