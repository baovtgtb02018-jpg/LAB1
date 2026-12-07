# BÁO CÁO YÊU CẦU 7 (Y7): KHAI THÁC AI CÓ KIỂM SOÁT
**Người thực hiện:** Tuệ

## 1. Prompt đã sử dụng để nhờ AI
- **Prompt 1:** "Hãy viết cho tôi bộ test case (bằng C# NUnit) để kiểm thử tự động trang web saucedemo.com, bao gồm các chức năng: Login, Inventory (sắp xếp sản phẩm), Cart (thêm/xóa sản phẩm) và Checkout. Sử dụng locator data-test để đảm bảo độ ổn định."
- **Prompt 2:** "Hãy viết cho tôi hàm WaitForErrorToAppear() trong BasePage dùng C# Selenium để chờ thông báo lỗi hiển thị trước khi assert."

---

## 2. Bảng chọn lọc Test Case do AI sinh ra (GIỮ / BỎ / SỬA)

| STT | Ca kiểm thử AI đề xuất | Quyết định | Lý do |
|-----|------------------------|------------|-------|
| 1 | Test đăng nhập thành công | GIỮ | Có thật trên saucedemo. |
| 2 | Test đăng nhập sai mật khẩu | GIỮ | Có thật, dùng để test data-driven. |
| 3 | Test thêm sản phẩm vào giỏ | GIỮ | Tính năng cốt lõi của trang. |
| 4 | Test thanh toán bằng thẻ tín dụng | BỎ | Trang saucedemo là trang demo, không có cổng thanh toán thật. |
| 5 | Test chức năng đổi ngôn ngữ | BỎ | Trang web hiện tại không có tính năng này. |
| 6 | Test upload ảnh đại diện | BỎ | Không có trong luồng nghiệp vụ của trang. |
| 7 | Test sắp xếp giá tăng dần | SỬA | AI dùng XPath quá dài, tôi đã sửa lại dùng `SelectElement` với locator `data-test`. |

---

## 3. Bắt lỗi AI (Thẩm định AI trả lời sai)

### Lần 1: AI viết code bị lỗi biên dịch (Prompt 1)
- **Lỗi sai của AI:** AI viết dòng lệnh `checkout.FillInfo(...).Continue();` và giải thích rằng có thể nối chuỗi (method chaining) để code ngắn gọn.
- **Tại sao sai:** Hàm `FillInfo` được định nghĩa là `void` (không trả về giá trị). Do đó, không thể gọi `.Continue()` ngay sau nó được.
- **Cách phát hiện và sửa:** Visual Studio gạch chân đỏ báo lỗi `CS0023`. Tôi đã tách thành 2 dòng riêng biệt: `checkout.FillInfo(...);` và `checkout.Continue();`. Build lại thì hết lỗi.

### Lần 2: AI viết code thừa và sai Namespace (Prompt 2)
- **Đoạn code AI sinh ra:**
```csharp
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using System;

namespace SauceDemoTests.Core // <-- AI tự bịa namespace
{
    public class BasePage
    {
        protected IWebDriver Driver;
        protected WebDriverWait Wait;

        public BasePage(IWebDriver driver)
        {
            Driver = driver;
            Wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
        }

        public IWebElement WaitForErrorToAppear() // <-- Trả về IWebElement là thừa
        {
            return Wait.Until(d =>
            {
                var errorElements = d.FindElements(By.CssSelector("[data-test='error']"));
if (errorElements.Count > 0 && errorElements[0].Displayed)
                {
                    return errorElements[0];
                }
                return null;
            });
        }
    }
}