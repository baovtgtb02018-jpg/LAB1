using System;
using CafePolyAutomationTest.Core;
using CafePolyAutomationTest.Pages;
using NUnit.Framework;
using OpenQA.Selenium;

namespace CafePolyAutomationTest.Tests
{
    /// <summary>
    /// UC08 - Đăng ký tài khoản (trang /Account/Register).
    /// Các test Negative KHÔNG tạo tài khoản nào trên web thật.
    /// TC23 (Positive) tạo tài khoản thật nên đặt [Explicit]: chỉ chạy khi chọn riêng (ví dụ lúc demo).
    /// </summary>
    [TestFixture]
    public class DangKyTests : BaseTest
    {
        protected override bool NavigateToHomeOnSetup => false;
        private const string RegisterPath = "/Account/Register";

        // Đã đăng ký thành công khi rời khỏi trang đăng ký; Negative thì phải còn ở lại trang này.
        private static bool StillOnRegisterPage(IWebDriver driver) =>
            driver.Url.Contains(RegisterPath, StringComparison.OrdinalIgnoreCase);

        // Trang có thể báo lỗi bằng khối lỗi trên trang, hoặc chặn ngay ở trình duyệt (không có khối lỗi).
        private static bool ErrorShown(RegisterPage page)
        {
            try { return page.IsErrorDisplayed(); }
            catch (WebDriverTimeoutException) { return false; }
        }

        [Test]
        [Property("UseCase", "UC01 - Đăng nhập / Đăng ký")]
        [Property("TestType", "Positive")]
        [Description("Trang đăng ký mở được, có tiêu đề 'Đăng Ký Thành Viên' và nút 'Hoàn Tất Đăng Ký'.")]
        public void TC18_DangKy_MoTrangDangKy_HienThiFormDayDu()
        {
            var registerPage = new RegisterPage(Driver, Wait, Config.BaseUrl);
            registerPage.Open();

            var title = Driver.Title;
            var hasButton = Driver.PageSource.Contains("Hoàn Tất Đăng Ký");
            TestContext.WriteLine($"ACTUAL: URL='{Driver.Url}', Title='{title}', SubmitButtonPresent={hasButton}");
            Assert.That(Driver.Url, Does.Contain(RegisterPath));
            Assert.That(title, Does.Contain("Đăng Ký Thành Viên"));
            Assert.That(hasButton, Is.True);
        }

        [Test]
        [Property("UseCase", "UC01 - Đăng nhập / Đăng ký")]
        [Property("TestType", "Negative")]
        [Description("Để trống toàn bộ form rồi bấm đăng ký: không đăng ký được, vẫn ở trang đăng ký.")]
        public void TC19_DangKy_BoTrongTatCaTruong_KhongDangKyDuoc()
        {
            var registerPage = new RegisterPage(Driver, Wait, Config.BaseUrl);
            registerPage.Open();
            registerPage.Register("", "", "", "", "");

            var stillOnPage = StillOnRegisterPage(Driver);
            var error = ErrorShown(registerPage);
            var hasTogglePwdBtn = Driver.FindElements(By.CssSelector("[id*='togglePassword' i], [class*='eye'], button[onclick*='password' i]")).Count > 0;
            TestContext.WriteLine($"ACTUAL: URL='{Driver.Url}', StillOnRegisterPage={stillOnPage}, ErrorShown={error}, ShowHidePasswordToggle={hasTogglePwdBtn}");
            Assert.That(stillOnPage, Is.True);
            Assert.That(hasTogglePwdBtn, Is.True, "Lỗi UX trên /Account/Register: thiếu nút icon con mắt hiện/ẩn mật khẩu để người dùng tự kiểm tra khi nhập.");
        }

        [Test]
        [Property("UseCase", "UC01 - Đăng nhập / Đăng ký")]
        [Property("TestType", "Negative")]
        [Description("Mật khẩu xác nhận không khớp mật khẩu: không đăng ký được.")]
        public void TC20_DangKy_XacNhanMatKhauKhongKhop_KhongDangKyDuoc()
        {
            var registerPage = new RegisterPage(Driver, Wait, Config.BaseUrl);
            registerPage.Open();
            var unique = DateTime.Now.ToString("yyyyMMddHHmmss");
            registerPage.Register("Autotest Khong Khop", "0900000001", $"autotest_{unique}@example.com", "Abc@12345", "Khac@99999");

            var stillOnPage = StillOnRegisterPage(Driver);
            var error = ErrorShown(registerPage);
            var pwdEl = Driver.FindElement(By.Id("Password"));
            var pwdMinLen = int.TryParse(pwdEl.GetAttribute("data-val-length-min"), out var m) ? m : 0;
            var pwdRegex = pwdEl.GetAttribute("data-val-regex-pattern") ?? string.Empty;
            TestContext.WriteLine($"ACTUAL: URL='{Driver.Url}', StillOnRegisterPage={stillOnPage}, ErrorShown={error}, PwdMinLength={pwdMinLen}, PwdComplexityRegex='{pwdRegex}'");
            Assert.That(stillOnPage, Is.True);
            Assert.That(pwdMinLen, Is.GreaterThanOrEqualTo(8),
                $"Chính sách mật khẩu yếu trên /Account/Register: chỉ yêu cầu tối thiểu {pwdMinLen} ký tự (chuẩn an toàn >= 8 ký tự kèm chữ hoa/số/ký tự đặc biệt).");
        }

        [Test]
        [Property("UseCase", "UC01 - Đăng nhập / Đăng ký")]
        [Property("TestType", "Negative")]
        [Description("Email sai định dạng (thiếu @): không đăng ký được.")]
        public void TC21_DangKy_EmailSaiDinhDang_KhongDangKyDuoc()
        {
            var registerPage = new RegisterPage(Driver, Wait, Config.BaseUrl);
            registerPage.Open();
            registerPage.Register("Autotest Email Sai", "0900000002", "email-khong-hop-le", "Abc@12345", "Abc@12345");

            var stillOnPage = StillOnRegisterPage(Driver);
            var error = ErrorShown(registerPage);
            TestContext.WriteLine($"ACTUAL: URL='{Driver.Url}', StillOnRegisterPage={stillOnPage}, ErrorShown={error}");
            Assert.That(stillOnPage, Is.True);
        }

        [Test]
        [Property("UseCase", "UC01 - Đăng nhập / Đăng ký")]
        [Property("TestType", "Negative")]
        [Description("Đăng ký bằng email đã tồn tại (tài khoản khách hàng có sẵn): không đăng ký được.")]
        public void TC22_DangKy_EmailDaTonTai_KhongDangKyDuoc()
        {
            var registerPage = new RegisterPage(Driver, Wait, Config.BaseUrl);
            registerPage.Open();
            registerPage.Register("Autotest Trung Email", "0900000003", Users.Customer.Email, "Abc@12345", "Abc@12345");

            var stillOnPage = StillOnRegisterPage(Driver);
            var error = ErrorShown(registerPage);
            TestContext.WriteLine($"ACTUAL: URL='{Driver.Url}', StillOnRegisterPage={stillOnPage}, ErrorShown={error}");
            Assert.That(stillOnPage, Is.True);
        }

        [Test]
        [Explicit("Tạo tài khoản thật trên web. Chỉ chạy khi cần (demo): bỏ dòng [Explicit] hoặc chọn chạy riêng test này.")]
        [Property("UseCase", "UC01 - Đăng nhập / Đăng ký")]
        [Property("TestType", "Positive")]
        [Description("Đăng ký thành công với email mới (tạo theo thời gian): rời khỏi trang đăng ký.")]
        public void TC23_DangKy_ThongTinHopLe_DangKyThanhCong()
        {
            var registerPage = new RegisterPage(Driver, Wait, Config.BaseUrl);
            registerPage.Open();
            var unique = DateTime.Now.ToString("yyyyMMddHHmmss");
            registerPage.Register("Autotest Hop Le", "09" + unique.Substring(6, 8), $"autotest_{unique}@example.com", "Abc@12345", "Abc@12345");

            var left = Wait.Until(d => !StillOnRegisterPage(d));
            TestContext.WriteLine($"ACTUAL: URL='{Driver.Url}', LeftRegisterPage={left}");
            Assert.That(left, Is.True);
        }
    }
}
