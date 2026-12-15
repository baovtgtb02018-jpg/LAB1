# Trợ lý "Hôm nay bạn cần gì?" – hướng dẫn ghép vào web CafePoly

Khối trợ lý nằm ở trang **Thực đơn** (`/CustomerOrder/Menu`): 3 nút gu, bấm một nút thì AI chọn 2-3 món
**có thật trong SQL Server** và hiển thị. Nếu AI lỗi / hết giờ / chưa có API key thì tự dùng gợi ý dự phòng
theo từ khóa, nên không bao giờ để trống màn hình.

Khớp với bộ test TC12–TC17 của Quỳnh (tiêu đề, đúng 3 chữ trên nút, class `.ai-suggest-item`).

## Các bước (khoảng 1–2 giờ)

**1. Kiểm tra loại web.** Code viết cho **ASP.NET Core MVC** (.NET 6 trở lên). Nếu web là ASP.NET MVC 5
(.NET Framework, có file `Global.asax`) thì báo lại, cần chỉnh code.

**2. Điền tên bảng, cột.** Chạy câu này trong trang quản lý database để biết tên:
```sql
SELECT TABLE_NAME, COLUMN_NAME, DATA_TYPE
FROM INFORMATION_SCHEMA.COLUMNS
ORDER BY TABLE_NAME, ORDINAL_POSITION;
```
Mở `Assistant/SqlAssistantData.cs`, sửa 4 hằng số ở đầu file: `MenuTable`, `MenuNameCol`, `MenuPriceCol`,
`MenuActiveCond` (nếu có cột trạng thái "đang bán" thì ghi điều kiện, ví dụ `DangBan = 1`).

**3. Chép file vào project web.**
- Thư mục `Assistant/` → vào project (giữ namespace `CafePoly.Assistant`, hoặc đổi cho khớp rồi sửa `using`).
- `Controllers/AssistantController.cs` → vào `Controllers/` (đổi namespace `CafePoly.Controllers` nếu project khác tên).
- `Views/Shared/_GoiYAssistant.cshtml` → vào `Views/Shared/`.

**4. Đăng ký dịch vụ.** Dán nội dung `Program.snippet.cs` vào `Program.cs`, trước `var app = builder.Build();`.
Dùng đúng tên chuỗi kết nối của web (thường `DefaultConnection`). Cần gói `Microsoft.Data.SqlClient`
(nếu web đã dùng EF với SQL Server thì thường có sẵn).

**5. Cấu hình.** Thêm mục `Assistant` (xem `appsettings.snippet.json`) vào `appsettings.json`.
**API key KHÔNG ghi vào file đưa lên GitHub.**
- Chạy trên máy: `dotnet user-secrets set "Assistant:ApiKey" "<key>"`
- Trên runasp.net: đặt trong `appsettings.Production.json` (thêm file này vào `.gitignore`) hoặc biến môi trường `Assistant__ApiKey`.

**6. Gắn khối vào trang Thực đơn.** Trong `Views/CustomerOrder/Menu.cshtml`, phía trên danh sách món, thêm:
```
<partial name="_GoiYAssistant" />
```

**7. Thử trên máy.**
- Mở trang Thực đơn: thấy tiêu đề "Hôm nay bạn cần gì?" và 3 nút, **chưa có món gợi ý nào** (TC17).
- Bấm từng nút: ra 2–3 món, mỗi gu ra danh sách khác nhau (TC16).
- Xóa thử API key: vẫn ra món (dự phòng).
- Bấm vào một món gợi ý: chuyển sang `/CustomerOrder/Menu?keyword=<tên món>`. **Kiểm tra trang Menu có đọc
  tham số `keyword` không**; nếu không, sửa dòng `a.href = ...` trong `_GoiYAssistant.cshtml`.

**8. Đưa lên runasp.net và thử lại.** Kiểm tra host có cho gọi ra `https://api.anthropic.com` không.
Nếu bị chặn thì chức năng vẫn chạy bằng gợi ý dự phòng nhưng **không phải AI**, cần báo lại cả nhóm.

**9. Báo Quỳnh** để điền locator vào `AssistantPage.cs`:
- `LauncherCss = ""` (khối luôn hiện sẵn, không có nút mở)
- `SuggestionItemCss = ".ai-suggest-item"`
- Khối nằm ở trang `/CustomerOrder/Menu`.

## Lưu ý
- Tên mô hình mặc định `claude-sonnet-5-5`; kiểm tra tên mới nhất tại https://docs.claude.com nếu gọi lỗi.
- API tính phí theo lượt dùng. Code có giới hạn 20 lượt/phút/IP và lưu tạm danh sách món 5 phút.
- Mình đã biên dịch được code và chạy thử logic bằng dữ liệu giả (AI trả đúng, AI bịa tên, API lỗi, thiếu key).
  **Chưa chạy trên web thật.** Bảo ghép xong chạy thử rồi báo lại nếu có lỗi.
