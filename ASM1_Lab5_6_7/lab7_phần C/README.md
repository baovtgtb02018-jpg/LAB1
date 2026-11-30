# Lab 7 — Phần C: Sinh code đúng chuẩn framework & Thẩm định AI (`ASM.*`)

## 1. Tính năng lựa chọn
- **Tính năng:** Thêm sản phẩm vào giỏ hàng, kiểm tra nội dung giỏ hàng và xóa sản phẩm khỏi giỏ hàng trên SauceDemo (`/inventory.html` -> `/cart.html`) trên nền project `AutomationTests.csproj` (`asm1`).
- **Sản phẩm sinh code:**
  - `Pages/CartPage.cs` (`ASM.Pages.CartPage` — Page Object mới cho trang giỏ hàng `/cart.html`)
  - Mở rộng `Pages/InventoryPage.cs` với các hành vi giỏ hàng (`ThemBackpackVaoGio`, `LaySoLuongBadgeGioHang`, `MoGioHang`)
  - `Tests/CartTests.cs` (`ASM.Tests.CartTests` — bộ test kiểm thử nghiệp vụ giỏ hàng theo chuẩn `BaseTest` & POM)

---

## 2. Prompt đầy đủ 4 thành phần đã sử dụng

```text
[1. VAI TRÒ]
Bạn là Senior QA Automation Engineer chuyên C# (.NET 10), NUnit 4 và Selenium WebDriver, thành thạo kiến trúc Page Object Model (POM) nhiều tầng.

[2. NGỮ CẢNH FRAMEWORK]
Dự án `AutomationTests.csproj` đang kiểm thử tự động trang SauceDemo theo kiến trúc:
- ASM.Config: TestConfig, ConfigReader, Config/appsettings.json (chứa BaseUrl, KHÔNG viết cứng URL trong file .cs).
- ASM.Core.BaseTest: abstract class quản lý [SetUp], [TearDown], instance field `protected IWebDriver driver`, `protected TestConfig config`, logging và chụp ảnh lỗi tự động.
- ASM.Pages.BasePage:
  `protected IWebDriver driver; protected WebDriverWait wait;`
  `protected IWebElement Tim(By locator)` / `protected IReadOnlyCollection<IWebElement> TimNhieu(By locator)` / `ClickElement(By)` / `EnterText(By, string)`
- Mẫu Page Object hiện có (Pages/LoginPage.cs):
  Locator là `private readonly By`, không trả về `IWebElement`, không đặt `Assert` trong Page, hàm chuyển trang trả về Page mới, hàm ở lại trang trả về `this`.

[3. YÊU CẦU RÕ]
Hãy sinh mã nguồn cho tính năng Giỏ hàng (SauceDemo):
1. Class `Pages/CartPage.cs` (namespace `ASM.Pages`, kế thừa `BasePage`):
   - `DaHienThi()` trả về `bool`, dùng `FindElements` và bắt `WebDriverTimeoutException` để trả `false`, không ném lỗi.
   - Đếm số sản phẩm trong giỏ, lấy danh sách tên sản phẩm, lấy danh sách giá sản phẩm, xóa Backpack khỏi giỏ, bấm Continue Shopping về `InventoryPage`, kiểm tra nút Checkout sẵn sàng.
2. Class `Tests/CartTests.cs` (namespace `ASM.Tests`, kế thừa `BaseTest`):
   - KHÔNG tạo `new ChromeDriver()`, KHÔNG viết `[SetUp]`, `[TearDown]`, KHÔNG ghi log trực tiếp, KHÔNG viết cứng URL, KHÔNG dùng `Thread.Sleep`.
   - Tái sử dụng `LoginPage`, `InventoryPage`, `CartPage` để viết test thêm sản phẩm vào giỏ & kiểm tra tên/giá/badge, và test xóa sản phẩm khỏi giỏ.

[4. ĐỊNH DẠNG ĐẦU RA]
Trả về đúng 2 khối code C# hoàn chỉnh (`Pages/CartPage.cs` và `Tests/CartTests.cs`), kèm ghi chú các phương thức cần bổ sung ở `InventoryPage.cs` nếu cần.
```

---

## 3. Bản nháp AI trả về & Bắt lỗi AI sai (Thẩm định trước khi commit)

Trong bản nháp ban đầu AI sinh ra, khi đối chiếu với DOM thật của SauceDemo và quy ước framework, đã phát hiện **3 lỗi nghiêm trọng** sau:

### Lỗi 1 (Bịa locator không có thật trên SauceDemo):
- **Đoạn AI sinh sai:**
  ```csharp
  private readonly By badgeGioHang = By.Id("cart-badge-count");
  private readonly By tenSanPhamTrongGio = By.ClassName("cart_item_title");
  ```
- **Vì sao sai & cách phát hiện:** Khi kiểm tra DOM trang thật (`saucedemo.com`) qua DevTools (`Ctrl+F`) và chạy thử Selenium, các locator trên trả về `0 of 0`. Locator thật trên SauceDemo là:
  - Badge giỏ hàng: `By.ClassName("shopping_cart_badge")`
  - Tên sản phẩm trong giỏ: `By.ClassName("inventory_item_name")`
- **Cách sửa:** Thay toàn bộ bằng locator thật đã xác minh trên DOM thật.

### Lỗi 2 (Dùng `Thread.Sleep` vi phạm chuẩn Explicit Wait):
- **Đoạn AI sinh sai:**
  ```csharp
  public CartPage MoGioHang()
  {
      ClickElement(nutMoGioHang);
      Thread.Sleep(1500);
      return new CartPage(driver);
  }
  ```
- **Vì sao sai:** Dùng `Thread.Sleep(1500)` gây chờ cứng lãng phí thời gian, dễ gây Flaky Test và vi phạm quy ước không dùng `Thread.Sleep` của framework.
- **Cách sửa:** Xóa `Thread.Sleep`, thay bằng `wait.Until(d => d.Url.Contains("cart.html"));` kết hợp `IgnoreExceptionTypes(typeof(NoSuchElementException), typeof(StaleElementReferenceException))` trong `BasePage`.

### Lỗi 3 (Đặt `Assert` trong Page & viết `[SetUp]` trong file test):
- **Đoạn AI sinh sai:** AI viết hàm kiểm tra gọi `Assert.That(...)` ngay trong `CartPage.cs` và sinh `[SetUp]` khởi tạo `loginPage = new LoginPage(driver)` trong `CartTests.cs`.
- **Vì sao sai:** Vi phạm nguyên tắc tách biệt trách nhiệm của POM (Page không chứa `Assert`, file test kế thừa `BaseTest` không chứa `[SetUp]`/`[TearDown]`).
- **Cách sửa:** Trả `List<string>` / `int` / `bool` từ `CartPage`, đưa toàn bộ `Assert.That(...)` về `CartTests.cs`, xóa `[SetUp]` khỏi `CartTests.cs`.

---

## 4. Tự chấm Checklist thẩm định 6 điểm

| # | Tiêu chí kiểm tra | Trạng thái | Cách kiểm & Ghi chú cụ thể |
|---|---|---|---|
| 1 | **Locator thật** | [x] Đạt | Xác minh trên DOM thật `/inventory.html` & `/cart.html`: `#add-to-cart-sauce-labs-backpack`, `.shopping_cart_badge`, `.shopping_cart_link`, `.cart_item`, `.inventory_item_name`, `.inventory_item_price`, `#remove-sauce-labs-backpack`, `#continue-shopping`, `#checkout`. |
| 2 | **Assert đúng nghiệp vụ** | [x] Đạt | `ThemSanPhamVaoGio_HienThiDungTrongGioHang` kiểm tra badge = `1`, mở `/cart.html` có tiêu đề `"Your Cart"`, `1` dòng sản phẩm, tên `"Sauce Labs Backpack"`, giá `29.99`, nút `Checkout` sẵn sàng; `XoaSanPhamKhoiGio_GioHangTrong` kiểm tra xóa xong còn `0` sản phẩm và quay về `InventoryPage` thì badge = `0`. |
| 3 | **Dùng wait** | [x] Đạt | 100% thao tác tìm phần tử đi qua `Tim()` / `TimNhieu()` / `ClickElement()` và `WebDriverWait`; `DaHienThi()` dùng `shortWait` 3s + `FindElements` và trả `false` khi timeout; **0 lần dùng `Thread.Sleep`**. |
| 4 | **Đúng chuẩn framework** | [x] Đạt | `CartPage : BasePage`, locator `private readonly By`, không trả `IWebElement`, không `Assert` trong Page; `CartTests : BaseTest`, không có `[SetUp]`/`[TearDown]`/`new ChromeDriver()`/URL viết cứng/log trong test. |
| 5 | **Không thừa** | [x] Đạt | Mọi locator và phương thức đều được dùng trực tiếp trong luồng test; không còn `using` hoặc biến thừa. |
| 6 | **Hiểu từng dòng** | [x] Đạt | Giải thích rõ từng phương thức giữ lại và xử lý triệt để `StaleElementReferenceException` khi chuyển trang React giữa `inventory.html` và `cart.html`. |

---

## 5. Kết quả chạy `dotnet build` và `dotnet test` trên `AutomationTests.csproj`

- **`dotnet build AutomationTests.csproj --no-restore`** (`logs/dotnet_build_output.txt`): `Build succeeded. 0 Error(s)` (0 lỗi biên dịch, chỉ cảnh báo offline NuGet audit `NU1900` khi không có internet; khi có mạng restore sạch hoàn toàn).
- **`dotnet test --filter "FullyQualifiedName~CartTests"`** (`logs/dotnet_test_cart_output.txt`): **Total: 2, Passed: 2, Failed: 0** (`16.7238 Seconds`).
- **`dotnet test` toàn bộ suite song song** (`logs/dotnet_test_full_suite_output.txt`): **Total: 10, Passed: 10, Failed: 0** (`38.4938 Seconds`).
