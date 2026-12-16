using CafePolyAutomationTest.Core;
using CafePolyAutomationTest.Pages;
using NUnit.Framework;
using OpenQA.Selenium;

namespace CafePolyAutomationTest.Tests
{
    /// <summary>
    /// Kiểm thử an toàn cho phân quyền, quên mật khẩu, đổi mật khẩu và hồ sơ cá nhân (UC01–UC04).
    /// Không gửi OTP Gmail thật, không đổi mật khẩu hoặc ghi đè dữ liệu tài khoản nhóm.
    /// </summary>
    [TestFixture]
    public class TaiKhoanBaoMatTests : BaseTest
    {
        protected override bool NavigateToHomeOnSetup => false;

        private AccountSecurityPage LoginAsCustomer()
        {
            var loginPage = new LoginPage(Driver, Wait, Config.BaseUrl);
            loginPage.Open();
            loginPage.Login(Users.Customer.Email, Users.Customer.Password);
            Assert.That(loginPage.IsCustomerMenuDisplayed(), Is.True, "Đăng nhập khách hàng phải thành công.");
            return new AccountSecurityPage(Driver, Wait, Config.BaseUrl);
        }

        [Test]
        [Property("UseCase", "UC01 - Đăng nhập / Đăng ký")]
        [Property("TestType", "Negative")]
        [Description("Khách hàng đã đăng nhập nhưng cố truy cập trang quản trị (/Staff) bị chặn 403 AccessDenied.")]
        public void TC29_UC01_KhachHangTruyCapTrangQuanLy_BiTuChoi403()
        {
            var secPage = LoginAsCustomer();
            secPage.GoToPath("/Staff");

            var denied = secPage.IsAccessDeniedDisplayed();
            TestContext.WriteLine($"ACTUAL: Khách hàng mở /Staff -> URL='{secPage.CurrentUrl}', AccessDenied403={denied}");
            Assert.That(denied, Is.True, "Khách hàng không được phép truy cập /Staff.");
        }

        [Test]
        [Property("UseCase", "UC02 - Quên mật khẩu OTP Gmail")]
        [Property("TestType", "Negative")]
        [Description("Mở trang /Account/ForgotPassword, kiểm tra đầy đủ form (#LockedLoginEmail, #Email) và bấm gửi khi để trống Email thì không gửi OTP.")]
        public void TC30_UC02_QuenMatKhau_MoFormVaEmailTrong_KhongGuiDuoc()
        {
            var secPage = new AccountSecurityPage(Driver, Wait, Config.BaseUrl);
            secPage.OpenForgotPassword();

            var formReady = secPage.IsForgotPasswordFormReady();
            var hasCaptcha = Driver.PageSource.Contains("recaptcha", System.StringComparison.OrdinalIgnoreCase) ||
                             Driver.PageSource.Contains("turnstile", System.StringComparison.OrdinalIgnoreCase) ||
                             Driver.FindElements(By.CssSelector("[id*='captcha' i], [class*='captcha' i]")).Count > 0;
            secPage.SubmitEmptyForgotPassword();
            var valMsg = secPage.GetForgotEmailValidationMessage();
            var stayedOnForgot = secPage.CurrentUrl.Contains("/Account/ForgotPassword");

            TestContext.WriteLine($"ACTUAL: FormReady={formReady}, URL='{secPage.CurrentUrl}', Validation='{valMsg}', HasAntiSpamCaptcha={hasCaptcha}");
            Assert.That(formReady, Is.True);
            Assert.That(stayedOnForgot, Is.True);
            Assert.That(hasCaptcha, Is.True, "Bảo mật chống spam OTP Gmail: trang /Account/ForgotPassword chưa tích hợp Captcha hoặc xác thực chống gửi OTP hàng loạt.");
        }

        [Test]
        [Property("UseCase", "UC03 - Đổi mật khẩu")]
        [Property("TestType", "Negative")]
        [Description("Khách hàng mở /Account/ChangePassword, nhập mật khẩu xác nhận không trùng khớp thì báo lỗi validate và không đổi mật khẩu thật.")]
        public void TC31_UC03_DoiMatKhau_XacNhanKhongKhop_KhongDoiDuoc()
        {
            var secPage = LoginAsCustomer();
            secPage.OpenChangePassword();
            var ready = secPage.IsChangePasswordFormReady();

            secPage.SubmitMismatchChangePassword(Users.Customer.Password, "Moi@123456", "Lech@999999");
            var errMsg = secPage.GetConfirmPasswordValidationMessage();
            var newPwdEl = Driver.FindElement(By.Id("NewPassword"));
            var newPwdMinLen = int.TryParse(newPwdEl.GetAttribute("data-val-length-min"), out var nm) ? nm : 0;
            var newPwdRegex = newPwdEl.GetAttribute("data-val-regex-pattern") ?? string.Empty;

            TestContext.WriteLine($"ACTUAL: FormReady={ready}, URL='{secPage.CurrentUrl}', Validation='{errMsg}', NewPwdMinLength={newPwdMinLen}, NewPwdRegex='{newPwdRegex}'");
            Assert.That(ready, Is.True);
            Assert.That(secPage.CurrentUrl, Does.Contain("/Account/ChangePassword"));
            Assert.That(errMsg, Does.Contain("không trùng khớp"));
            Assert.That(newPwdMinLen, Is.GreaterThanOrEqualTo(8),
                $"Chính sách đổi mật khẩu yếu trên /Account/ChangePassword: #NewPassword chỉ yêu cầu tối thiểu {newPwdMinLen} ký tự (cần >= 8 ký tự kèm độ phức tạp).");
        }

        [Test]
        [Property("UseCase", "UC04 - Sửa thông tin cá nhân")]
        [Property("TestType", "Positive")]
        [Description("Khách hàng mở /Account/Profile thấy đúng họ tên/email; bỏ trống Họ tên khi lưu thì bị chặn validate mà không làm hỏng dữ liệu.")]
        public void TC32_UC04_HoSoCaNhan_HienThiVaKiemTraBoTrongTen()
        {
            var secPage = LoginAsCustomer();
            secPage.OpenProfile();

            var fullName = secPage.GetProfileFullName();
            var email = secPage.GetProfileEmail();

            secPage.SubmitEmptyProfileFullName();
            var errMsg = secPage.GetFullNameValidationMessage();

            TestContext.WriteLine($"ACTUAL: FullName='{fullName}', Email='{email}', EmptyNameValidation='{errMsg}'");
            Assert.That(fullName, Is.Not.Empty);
            Assert.That(email, Is.EqualTo(Users.Customer.Email).IgnoreCase);
            Assert.That(secPage.CurrentUrl, Does.Contain("/Account/Profile"));
            Assert.That(errMsg, Does.Contain("Họ và tên").Or.Contains("fill").Or.Contains("nhập").IgnoreCase);
        }
    }
}
