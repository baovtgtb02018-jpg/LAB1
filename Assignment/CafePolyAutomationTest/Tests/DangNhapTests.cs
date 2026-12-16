using CafePolyAutomationTest.Core;
using CafePolyAutomationTest.Pages;
using NUnit.Framework;
using OpenQA.Selenium;

namespace CafePolyAutomationTest.Tests
{
    [TestFixture]
    public class DangNhapTests : BaseTest
    {
        protected override bool NavigateToHomeOnSetup => false;
        [Test]
        [Property("UseCase", "UC01 - Đăng nhập / Đăng ký")]
        [Property("TestType", "Negative")]
        [Description("Đăng nhập thất bại và hiển thị thông báo lỗi trên trang đăng nhập.")]
        public void TC05_DangNhap_SaiMatKhau_HienThiThongBaoLoi()
        {
            var loginPage = new LoginPage(Driver, Wait, Config.BaseUrl);
            loginPage.Open();
            loginPage.Login(Users.InvalidLogin.Email, Users.InvalidLogin.Password);

            var errorDisplayed = loginPage.IsErrorMessageDisplayed();
            var rememberReqMsg = Driver.FindElement(By.Id("RememberMe")).GetAttribute("data-val-required") ?? string.Empty;
            var actual = !rememberReqMsg.Contains("field is required", StringComparison.OrdinalIgnoreCase) && errorDisplayed
                ? "Đăng nhập thất bại và đã hiển thị thông báo lỗi chuẩn tiếng Việt trên trang đăng nhập."
                : $"Lỗi Localization trên /Account/Login: #RememberMe đang chứa chuỗi tiếng Anh '{rememberReqMsg}'.";
            TestContext.WriteLine($"ACTUAL: {actual}");

            Assert.That(errorDisplayed, Is.True);
            Assert.That(rememberReqMsg, Does.Not.Contain("field is required").IgnoreCase,
                $"Thông báo bắt buộc của #RememberMe chưa Việt hóa hoàn toàn: '{rememberReqMsg}'.");
        }

        [Test]
        [Property("UseCase", "UC01 - Đăng nhập / Đăng ký")]
        [Property("TestType", "Positive")]
        [Description("Đăng nhập thành công với tài khoản khách hàng và hiển thị menu tài khoản khách hàng.")]
        public void TC06_DangNhap_ThanhCong_TaiKhoanKhachHang()
        {
            var loginPage = new LoginPage(Driver, Wait, Config.BaseUrl);
            loginPage.Open();
            loginPage.Login(Users.Customer.Email, Users.Customer.Password);

            var customerMenuVisible = loginPage.IsCustomerMenuDisplayed();
            var existsInDb = DatabaseHelper.UserExistsByEmail(Config, Users.Customer.Email);
            var actual = (customerMenuVisible && existsInDb)
                ? "Đăng nhập thành công với tài khoản khách hàng và hiển thị menu tài khoản khách hàng."
                : $"Không hiển thị menu tài khoản khách hàng (Hiển thị={customerMenuVisible}, Tồn tại DB={existsInDb}).";
            TestContext.WriteLine($"ACTUAL: {actual}");

            Assert.That(customerMenuVisible, Is.True);
            Assert.That(existsInDb, Is.True);
        }

        [Test]
        [Property("UseCase", "UC01 - Đăng nhập / Đăng ký")]
        [Property("TestType", "Positive")]
        [Description("Đăng nhập thành công với tài khoản quản lý và hiển thị menu quản lý.")]
        public void TC07_DangNhap_ThanhCong_TaiKhoanQuanLy()
        {
            var loginPage = new LoginPage(Driver, Wait, Config.BaseUrl);
            loginPage.Open();
            loginPage.Login(Users.Manager.Email, Users.Manager.Password);

            var adminMenuVisible = loginPage.IsAdminMenuDisplayed();
            var existsInDb = DatabaseHelper.UserExistsByEmail(Config, Users.Manager.Email);
            var actual = (adminMenuVisible && existsInDb)
                ? "Đăng nhập thành công với tài khoản quản lý và hiển thị menu quản lý."
                : $"Không hiển thị menu quản lý (Hiển thị={adminMenuVisible}, Tồn tại DB={existsInDb}).";
            TestContext.WriteLine($"ACTUAL: {actual}");

            Assert.That(adminMenuVisible, Is.True);
            Assert.That(existsInDb, Is.True);
        }

        [Test]
        [Property("UseCase", "UC01 - Đăng nhập / Đăng ký")]
        [Property("TestType", "Positive")]
        [Description("Đăng nhập bằng tài khoản khách hàng rồi đăng xuất; menu tài khoản (#userMenuDropdown) biến mất.")]
        public void TC27_DangXuat_SauKhiDangNhap()
        {
            var loginPage = new LoginPage(Driver, Wait, Config.BaseUrl);
            loginPage.Open();
            loginPage.Login(Users.Customer.Email, Users.Customer.Password);
            Assert.That(loginPage.IsCustomerMenuDisplayed(), Is.True);

            loginPage.Logout();

            var loggedOut = loginPage.IsLoggedOut();
            var actual = loggedOut
                ? $"Đã đăng xuất thành công, menu tài khoản biến mất (URL: '{loginPage.CurrentUrl}')."
                : $"Đăng xuất chưa thành công, menu tài khoản vẫn hiển thị (URL: '{loginPage.CurrentUrl}').";
            TestContext.WriteLine($"ACTUAL: {actual}");
            Assert.That(loggedOut, Is.True);
        }
    }
}
