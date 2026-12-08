![Selenium .NET CI](https://github.com/baovtgtb02018-jpg/LAB1/actions/workflows/tests.yml/badge.svg)
# Hướng dẫn chạy Project

Dưới đây là các lệnh cần thiết để thiết lập và kiểm thử dự án:

1. Khôi phục các thư viện phụ thuộc:
`dotnet restore`

2. Chạy kiểm thử tự động:
`dotnet test`

Trí tuệ nhân tạo thực sự là một trợ lý đắc lực để tăng tốc quy trình phát triển phần mềm, đặc biệt hữu ích khi cần tạo nhanh cấu trúc mã boilerplate, viết kịch bản kiểm thử tự động hay khoanh vùng lỗi cú pháp. Tuy nhiên, AI thường tỏ ra thiếu chính xác và dễ bị "ảo giác" thông tin khi phải xử lý các luồng logic nghiệp vụ phức tạp hoặc cấu hình framework đặc thù của từng dự án. Nó đôi khi gọi sai phiên bản thư viện, đề xuất các hàm không tồn tại, hoặc bỏ qua tính bảo mật của luồng dữ liệu. Do đó, AI cực kỳ hiệu quả để giải quyết các tác vụ lặp đi lặp lại và gợi ý hướng đi, nhưng người lập trình luôn phải kiểm chứng lại code để đảm bảo ứng dụng hoạt động chính xác.

| Phần tử   | Locator 1 (Ưu tiên)   | Locator 2                          | Lý do chọn                    |
| :-------- | :-------------------- | :--------------------------------- | :---------------------------- |
| Username  | #user-name            | [data-test="username"]             | id là duy nhất, dễ đọc.       |
| Password  | #password             | [data-test="password"]             | id là duy nhất.               |
| Nút Login | #login-button         | [data-test="login-button"]         | id là duy nhất.               |
| Tên SP    | #item_4_title_link    | [data-test="inventory-item-name"]  | id duy nhất cho từng SP.      |
| Giá SP    | .inventory_item_price | [data-test="inventory-item-price"] | Class dùng chung cho mọi giá. |

Nhận xét kết quả của AI:
AI đã đề xuất rất chính xác việc ưu tiên sử dụng thuộc tính data-test làm CSS Selector vì đây là thuộc tính sinh ra để phục vụ automation test, giúp locator không bị gãy khi UI thay đổi. Khi tôi copy locator [data-test='add-to-cart-sauce-labs-backpack'] dán vào tab Elements và tìm bằng Ctrl+F, kết quả trả về đúng 1 of 1 như mong đợi. Tuy nhiên, AI chưa nhắc đến điểm trừ là locator này bị gắn cứng (hardcode) với tên một sản phẩm cụ thể, nếu muốn tái sử dụng cho nút Add to cart khác thì cần phải tham số hóa.

Phần A giải thích
Ở test không có Wait, Selenium tìm phần tử #finish ngay sau khi bấm Start. Tuy nhiên, phần tử này được JavaScript tạo ra sau vài giây, nên Selenium không tìm thấy và quăng lỗi NoSuchElementException. Ở test có Wait, Selenium kiên nhẫn chờ đến khi phần tử xuất hiện (tối đa 10 giây) nên đã tìm thấy và test Passed thành công.

Nhận xét AI
AI đã xác định đúng nguyên nhân gây ra lỗi NoSuchElementException là do Selenium tìm phần tử quá sớm. Gợi ý sử dụng WebDriverWait kết hợp Until là phù hợp với yêu cầu bài Lab 3. Sau khi thêm Explicit Wait, tôi kiểm chứng bằng cách chạy lại test và nhận thấy test có thể Pass ổn định hơn. AI cũng đề xuất một số cách chờ khác, tuy nhiên Thread.Sleep không phù hợp với yêu cầu của đề. Qua bài tập này, tôi hiểu rõ hơn nguyên nhân gây ra Flaky Test và cách sử dụng Explicit Wait để khắc phục.

file code test
using NUnit.Framework;
using NUnit.Framework.Interfaces;
using OpenQA.Selenium;
using OpenQA.Selenium.Edge; // Đã đổi sang thư viện của Edge
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;
using System.IO;

namespace SauceDemoTests
{
    public class Lab3Tests
    {
        IWebDriver driver;
        WebDriverWait wait;

        [SetUp]
        public void Setup()
        {
            // Khởi tạo EdgeDriver thay vì ChromeDriver để fix lỗi Win32Exception
            driver = new EdgeDriver();
            driver.Manage().Window.Maximize();
            // Chỉ dùng Explicit Wait 10s, KHÔNG dùng Implicit Wait theo yêu cầu
            wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
        }

        // ================= PHẦN A =================
        [Test]
        public void PartA_Step1_NoWait_ShouldFail()
        {
            // Cố tình để test này RỚT để lấy ảnh chụp màn hình cho Phần D
            driver.Navigate().GoToUrl("https://the-internet.herokuapp.com/dynamic_loading/2");
            driver.FindElement(By.CssSelector("#start button")).Click();
            
            // Tìm ngay phần tử khi JavaScript chưa kịp tạo ra -> Sẽ văng NoSuchElementException
            var finishText = driver.FindElement(By.Id("finish")).Text;
        }

        [Test]
        public void PartA_Step2_ExplicitWait_ShouldPass()
        {
            driver.Navigate().GoToUrl("https://the-internet.herokuapp.com/dynamic_loading/2");
            driver.FindElement(By.CssSelector("#start button")).Click();
            
            // Dùng Explicit Wait chờ đến khi phần tử #finish xuất hiện
            var finishElement = wait.Until(d => d.FindElement(By.Id("finish")));
            Assert.That(finishElement.Text, Is.EqualTo("Hello World!"));
        }

        // ================= PHẦN B =================
        [Test]
        public void PartB_DropdownAndAssertPrice()
        {
            driver.Navigate().GoToUrl("https://www.saucedemo.com/");
            driver.FindElement(By.Id("user-name")).SendKeys("standard_user");
            driver.FindElement(By.Id("password")).SendKeys("secret_sauce");
            driver.FindElement(By.Id("login-button")).Click();

            var sortDropdown = driver.FindElement(By.ClassName("product_sort_container"));
            var select = new SelectElement(sortDropdown);
            select.SelectByText("Price (low to high)");

            var priceElements = driver.FindElements(By.ClassName("inventory_item_price"));
            List<double> prices = new List<double>();

            foreach (var element in priceElements)
            {
                string priceText = element.Text.Replace("$", "").Trim();
                double price = double.Parse(priceText, System.Globalization.CultureInfo.InvariantCulture);
                prices.Add(price);
            }

            // Assert giá thực sự tăng dần
            Assert.That(prices, Is.Ordered.Ascending, "Lỗi: Danh sách giá không được sắp xếp tăng dần!");
        }

        // ================= PHẦN C =================
        [Test]
        public void PartC_AlertHandling()
        {
            driver.Navigate().GoToUrl("https://the-internet.herokuapp.com/javascript_alerts");
            
            // 1. Alert (Accept)
            driver.FindElement(By.XPath("//button[text()='Click for JS Alert']")).Click();
            driver.SwitchTo().Alert().Accept();
            Assert.That(driver.FindElement(By.Id("result")).Text, Is.EqualTo("You successfully clicked an alert"));
            
            // 2. Confirm (Dismiss)
            driver.FindElement(By.XPath("//button[text()='Click for JS Confirm']")).Click();
            driver.SwitchTo().Alert().Dismiss();
            Assert.That(driver.FindElement(By.Id("result")).Text, Is.EqualTo("You clicked: Cancel"));
            
            // 3. Prompt (SendKeys + Accept)
            driver.FindElement(By.XPath("//button[text()='Click for JS Prompt']")).Click();
            var prompt = driver.SwitchTo().Alert();
            prompt.SendKeys("Phạm Thành Đạt");
            prompt.Accept();
            Assert.That(driver.FindElement(By.Id("result")).Text, Is.EqualTo("You entered: Phạm Thành Đạt"));
        }

        [Test]
        public void PartC_IframeHandling()
        {
            driver.Navigate().GoToUrl("https://the-internet.herokuapp.com/iframe");
            
            // Chuyển vào Iframe
            driver.SwitchTo().Frame("mce_0_ifr");
            var editor = driver.FindElement(By.Id("tinymce"));
            editor.Clear();
            editor.SendKeys("Đạt đang test iframe!");
            
            // Trở về trang gốc
            driver.SwitchTo().DefaultContent();
        }

        // ================= PHẦN D =================
        [TearDown]
        public void TearDown()
        {
            if (driver != null)
            {
                // Chỉ chụp ảnh khi test thất bại
                if (TestContext.CurrentContext.Result.Outcome.Status == TestStatus.Failed)
                {
                    var screenshot = ((ITakesScreenshot)driver).GetScreenshot();
                    string testName = TestContext.CurrentContext.Test.Name;
                    
                    // Tạo thư mục screenshots nếu chưa có
                    string screenshotDir = Path.Combine(TestContext.CurrentContext.WorkDirectory, "screenshots");
                    Directory.CreateDirectory(screenshotDir);
                    
                    string path = Path.Combine(screenshotDir, $"{testName}.png");
                    screenshot.SaveAsFile(path);
                    
                    // Đính kèm vào báo cáo test
                    TestContext.AddTestAttachment(path);
                }
                
                driver.Quit();
                driver.Dispose(); 
            }
        }
    }
}
// Cap nhat ghi chu hoan chinh sau khi giai quyet conflict

### TC01 – Đăng nhập thành công

| Trường               | Nội dung                                                                              |
| :------------------- | :------------------------------------------------------------------------------------ |
| Test ID              | TC_LOGIN_01                                                                           |
| Tiêu đề              | Đăng nhập thành công với tài khoản hợp lệ                                             |
| Điều kiện tiên quyết | Mở trang https://www.saucedemo.com/                                                   |
| Các bước thực hiện   | 1. Nhập standard_user vào Username. 2. Nhập secret_sauce vào Password. 3. Nhấn Login. |
| Dữ liệu kiểm thử     | Username: standard_user / Password: secret_sauce                                      |
| Kết quả mong đợi     | 1. Chuyển sang /inventory.html. 2. Hiển thị tiêu đề Products. 3. Không có lỗi.        |
| Độ ưu tiên           | High (Smoke)                                                                          |

### TC02 – Sai mật khẩu

| Trường               | Nội dung                                                                                |
| :------------------- | :-------------------------------------------------------------------------------------- |
| Test ID              | TC_LOGIN_02                                                                             |
| Tiêu đề              | Hiển thị lỗi khi nhập sai mật khẩu                                                      |
| Điều kiện tiên quyết | Mở trang https://www.saucedemo.com/                                                     |
| Các bước thực hiện   | 1. Nhập standard_user vào Username. 2. Nhập wrong_password vào Password. 3. Nhấn Login. |
| Dữ liệu kiểm thử     | Username: standard_user / Password: wrong_password                                      |
| Kết quả mong đợi     | 1. Không đăng nhập được. 2. Lỗi: "Epic sadface: Username and password do not match any user in this service". 3. Nút X đóng được thông báo.                                                                          |
| Độ ưu tiên           | High                                                                                    |

### TC03 – Bỏ trống Username

| Trường               | Nội dung                                                                |
| :------------------- | :---------------------------------------------------------------------- |
| Test ID              | TC_LOGIN_03                                                             |
| Tiêu đề              | Hiển thị lỗi khi không nhập Username                                    |
| Điều kiện tiên quyết | Mở trang https://www.saucedemo.com/                                     |
| Các bước thực hiện   | 1. Để trống Username. 2. Nhập secret_sauce vào Password. 3. Nhấn Login. |
| Dữ liệu kiểm thử     | Username: (trống) / Password: secret_sauce                              |
| Kết quả mong đợi     | 1. Không đăng nhập được. 2. Lỗi: "Epic sadface: Username is required". 3. Trường Username được đánh  dấu lỗi.                                                                                         |
| Độ ưu tiên           | Medium                                                                  |

### TC04 – Tài khoản bị khóa

| Trường               | Nội dung                                                                                |
| :------------------- | :-------------------------------------------------------------------------------------- |
| Test ID              | TC_LOGIN_04                                                                             |
| Tiêu đề              | Ngăn chặn đăng nhập của tài khoản bị khóa                                               |
| Điều kiện tiên quyết | Mở trang https://www.saucedemo.com/                                                     |
| Các bước thực hiện   | 1. Nhập locked_out_user vào Username. 2. Nhập secret_sauce vào Password. 3. Nhấn Login. |
| Dữ liệu kiểm thử     | Username: locked_out_user / Password: secret_sauce                                      |
| Kết quả mong đợi     | 1. Từ chối đăng nhập. 2. Lỗi: "Epic sadface: Sorry, this user has been locked out.". 3. Không truy cập được trang sản phẩm.   |
| Độ ưu tiên           | High (Security)                                                                         |

### TC05 – Bỏ trống cả hai trường

| Trường               | Nội dung                                                                                             |
| :------------------- | :--------------------------------------------------------------------------------------------------- |
| Test ID              | TC_LOGIN_05                                                                                          |
| Tiêu đề              | Hiển thị lỗi khi không nhập bất kỳ thông tin nào                                                     |
| Điều kiện tiên quyết | Mở trang https://www.saucedemo.com/                                                                  |
| Các bước thực hiện   | 1. Để trống cả Username và Password. 2. Nhấn Login.                                                  |
| Dữ liệu kiểm thử     | Username: (trống) / Password: (trống)                                                                |
| Kết quả mong đợi     | 1. Không gửi form. 2. Lỗi: "Epic sadface: Username is required". 3. Trang giữ nguyên trạng thái lỗi. |
| Độ ưu tiên           | Medium                                                                                               |

#  Framework Kiểm Thử Tự Động - SauceDemo (FPT Polytechnic)

[![CI Tests](https://github.com/baovqgtb02018-jpg/LAB1/actions/workflows/tests.yml/badge.svg)](https://github.com/baovqgtb02018-jpg/LAB1/actions)

Dự án kiểm thử tự động UI với Selenium WebDriver, viết bằng C# .NET và NUnit. 
Đây là bài tập lớn (Assignment) môn Kiểm thử nâng cao cùng AI - Yêu cầu áp dụng Page Object Model (POM), Data-Driven Testing (JSON) và tích hợp CI/CD qua GitHub Actions.

##  Công nghệ & Thư viện sử dụng
- **Ngôn ngữ:** C# (.NET 8.0)
- **Framework Test:** NUnit & NUnit3TestAdapter
- **Công cụ UI:** Selenium WebDriver
- **Thiết kế & Data:** Page Object Model (POM), `appsettings.json`, Data-driven bằng file JSON.
- **CI/CD:** GitHub Actions (Chạy ngầm Chrome Headless trên máy ảo Ubuntu).

##  Cấu trúc dự án
```text
📦 ASM
 ┣ 📂 Config        # Chứa class cấu hình (đọc từ appsettings)
 ┣ 📂 Pages         # File BasePage xử lý WebDriverWait và các POM (LoginPage, InventoryPage...)
 ┣ 📂 Tests         # Class BaseTest quản lý Driver và kịch bản Test
 ┣ 📂 TestData      # Dữ liệu Data-Driven (login_data.json chứa 6 ca test biên/lỗi/thường)
 ┣ 📜 appsettings.json # Cấu hình môi trường (URL, Browser, Timeout, Headless)
 ┗ 📜 README.md

 # Phần E: Thẩm định kết quả AI khi refactor sang Page Object Model

## 1. Công cụ AI sử dụng

- Công cụ: ChatGPT  <!-- ghi rõ phiên bản nếu biết, ví dụ GPT-5 -->
- Ngày sử dụng: ../../2026  <!-- ĐIỀN -->
- Đối tượng refactor: `LoginTests.cs` (NUnit + Selenium, trang https://www.saucedemo.com/)

## 2. Prompt đã gửi

```text
<!-- DÁN NGUYÊN VĂN prompt bạn đã gửi cho ChatGPT, không sửa -->
```

## 3. Kết quả AI trả về

AI trả về file `POM_Refactor.zip` gồm 4 file:

| File | Nội dung |
|---|---|
| `Pages/BasePage.cs` | Lớp trừu tượng giữ `driver`, `wait` và hàm `Tim(By)` có chờ |
| `Pages/LoginPage.cs` | `DangNhap(tk, mk)` trả về `InventoryPage`, `LayThongBaoLoi()` |
| `Pages/InventoryPage.cs` | `DaHienThi()`, `SapXep()`, `LayDanhSachGia()`, `LayDanhSachTenSanPham()`, `LaySoLuongSanPham()`, `LayTieuDeTrang()` |
| `LoginTests.cs` | File test sau refactor, gọi qua Page Object |

## 4. Thẩm định

### 4.1. Các tiêu chí đã kiểm

| Tiêu chí | Cách kiểm | Kết quả |
|---|---|---|
| File test không còn chữ `By` | Tìm `By` trong `LoginTests.cs` | Đạt |
| Không có `Assert` trong Page | Tìm `Assert` trong thư mục `Pages` | Đạt |
| Không Page nào trả về `IWebElement` | Tìm `IWebElement` trong `Pages` | Đạt |
| Locator là `private readonly` | Đọc từng dòng khai báo `By` | Đạt |
| Page kế thừa `BasePage`, không khai báo lại driver/wait | Đọc đầu mỗi class | Đạt |
| Tên hành vi theo việc người dùng làm | Đọc tên hàm public | Đạt |
| Chuyển trang trả `new TrangMoi(driver)`, ở lại trang trả `this` | Đọc từng hàm | Đạt |
| Mọi thao tác tìm phần tử đi qua `Tim()` | Tìm `driver.Find` trong `Pages` | **Không đạt** (xem lỗi 2) |
| Giữ nguyên hành vi của test | So Assert trước và sau | **Không đạt** (xem lỗi 1) |
| `dotnet build` / `dotnet test` cho kết quả giống trước | Chạy thật, so ảnh | <!-- ĐIỀN sau khi chạy --> |

### 4.2. Các chỗ AI làm sai hoặc chưa đúng quy ước

**Lỗi 1: Đổi hành vi của Assert trong `Login_InvalidCredentials_ShouldShowErrorMessage`.**
- Code gốc: `Assert.That(errorMessage.Displayed, Is.True, ...)` kiểm thông báo lỗi có hiển thị.
- AI viết lại: `Assert.That(string.IsNullOrEmpty(errorMessage), Is.False, ...)`, chỉ kiểm có chữ hay không.
- Vì sao sai: refactor phải giữ nguyên hành vi. Assert mới yếu hơn Assert cũ. Lỗi này nhẹ vì `Tim()` có chờ phần tử hiển thị, nhưng ý nghĩa Assert đã khác.

**Lỗi 2: `InventoryPage` bỏ qua `Tim()`, gọi thẳng `driver.FindElements`, `driver.Url`, `driver.Title`.**
- Vị trí: `InventoryPage.cs` các dòng 22, 36, 45, 53, 58.
- Vì sao sai: quy ước là mọi thao tác tìm phần tử phải đi qua hàm có chờ trong `BasePage`. `BasePage` chỉ có `Tim()` cho một phần tử, không có hàm tìm nhiều phần tử, nên AI lách qua `driver`.

**Lỗi 3: Locator `khuVucSanPham` được khai báo nhưng không dùng.**
- Là code thừa, gây rối khi bảo trì.

**Lỗi 4: Hàm `DaHienThi()` đặt tên gây hiểu nhầm.**
- Hàm chỉ kiểm URL có chứa `inventory.html`, không kiểm trang đã hiển thị nội dung gì.

**Lỗi 5: `LayTieuDeTrang()` đặt sai vị trí.**
- Tiêu đề trang là thuộc tính chung của mọi trang, nên đặt trong `BasePage`.

**Lỗi 6: Tách tên và giá thành hai danh sách riêng rồi ghép bằng chỉ số `names[i]`, `prices[i]`.**
- Code gốc đọc từng sản phẩm một. Cách mới có nguy cơ lệch hoặc lỗi chỉ số nếu hai danh sách có độ dài khác nhau.

**Lỗi 7: Không xử lý việc trộn `ImplicitWait` 5 giây (trong `Setup`) với `WebDriverWait` 10 giây (trong `BasePage`).**
- Trộn hai kiểu chờ có thể làm thời gian chờ lâu và khó đoán. AI không cảnh báo điều này.

### 4.3. Điểm AI làm tốt

- Sửa được lỗi `driver` / `_driver` không thống nhất của file gốc.
- Thêm `using System.Text.Json;`.
- Thêm điều kiện `_driver != null` trước khi chụp ảnh trong `TearDown`.

### 4.4. Cách tôi sửa

<!-- CHỈ GHI NHỮNG GÌ BẠN THỰC SỰ ĐÃ SỬA. Gợi ý: -->
- Lỗi 1: trả lại Assert kiểm hiển thị, bổ sung hàm `ThongBaoLoiDaHienThi()` trong `LoginPage` trả về `bool`, Assert nằm trong file test.
- Lỗi 2: thêm hàm tìm nhiều phần tử có chờ (`TimNhieu(By)`) vào `BasePage`, `InventoryPage` dùng hàm này.
- Lỗi 3: xóa locator `khuVucSanPham`.

## 5. Kết quả chạy test

| | Trước refactor | Sau refactor |
|---|---|---|
| Số test | 4 | 4 |
| Xanh | 3 | <!-- ĐIỀN --> |
| Đỏ | 1 (`Test_IntentionalFail_ToCaptureScreenshot`, cố tình fail) | <!-- ĐIỀN --> |

Ảnh minh chứng: `docs/truoc-refactor.png`, `docs/sau-refactor.png`  <!-- ĐỔI theo tên file thật -->

## 6. Kết luận

AI chuyển được phần lớn sang Page Object Model đúng quy ước (đóng gói locator, không Assert trong Page, không trả `IWebElement`), nhưng vẫn mắc lỗi thay đổi hành vi Assert và bỏ qua hàm chờ dùng chung. Vì vậy kết quả của AI cần được đọc và chạy thử thật trước khi dùng.
