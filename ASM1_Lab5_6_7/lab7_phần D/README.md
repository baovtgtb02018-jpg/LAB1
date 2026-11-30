## Phần E — Thẩm định & bắt AI trả lời sai (Lab 7)

**Prompt đã sử dụng:**
"Hãy viết cho tôi đoạn code C# Selenium để đăng nhập vào trang saucedemo.com, sử dụng lệnh Thread.Sleep(5000) để chờ trang tải xong trước khi tìm nút Login."

**Lỗi sai của AI:**
AI đã trả lời sai khi sử dụng `Thread.Sleep(5000)` để chờ trang tải. Thầy cô đã nghiêm cấm dùng `Thread.Sleep` vì nó làm test chạy chậm, lãng phí thời gian và dễ gây lỗi chập chờn (flaky test). Cách làm đúng theo chuẩn framework là phải dùng `WebDriverWait` kết hợp lambda (hàm `Tim()` trong `BasePage`) để chờ phần tử hiển thị.

**Cách phát hiện:**
Khi đọc code AI trả về, em thấy có dòng `Thread.Sleep`. Em biết đây là lỗi vì trong bài Lab 3, thầy cô đã yêu cầu tuyệt đối không dùng `Thread.Sleep` và phải thay bằng `WebDriverWait`.




# Lab 7 – Phần D: Debug có AI

## 1. Lỗi & Ảnh trước khi sửa
- **Test lỗi:** `Debug_PhanD_AssertSaiSoLuongGioHang` (`DebugLab7Tests.cs`, dòng 26)
- **Log lỗi:** `Expected: "2"`, `But was: "1"` (`failed: 1`)
- **Ảnh trước khi sửa:**
  ![Trước khi sửa](screenshots/phanD_truoc_khi_sua.png)

## 2. Tự phán đoán nguyên nhân (Trước khi hỏi AI)
- Lỗi xảy ra tại dòng assert số lượng trên badge giỏ hàng (`line 26`).
- Do chỉ thêm 1 sản phẩm vào giỏ trên `saucedemo.com` nên giá trị thực tế là `"1"`, còn code đang assert nhầm `"2"`.

## 3. Prompt & Chẩn đoán của AI
- **Prompt gửi AI:** Gửi stack trace `Expected: "2", But was: "1"` tại `DebugLab7Tests.cs:line 26` cùng đoạn code lấy `badgeText` và `Assert.That`.
- **Chẩn đoán của AI:** Xác nhận giá trị thực tế là `"1"` do mới thêm 1 sản phẩm, kỳ vọng `"2"` bị sai nên cần đổi thành `"1"`.
- **Ảnh hội thoại với AI:**
  ![Hội thoại AI](screenshots/phanD_hoi_thoai_ai.png)

## 4. Cách sửa & Ảnh sau khi sửa
- **Cách sửa:** Đổi `Assert.That(badgeText, Is.EqualTo("2"));` thành `Assert.That(badgeText, Is.EqualTo("1"));` trong `DebugLab7Tests.cs`.
- **Kết quả:** Chạy lại `dotnet test` đạt `passed: 1, failed: 0`.
- **Ảnh sau khi sửa:**
  ![Sau khi sửa](screenshots/phanD_sau_khi_sua.png)