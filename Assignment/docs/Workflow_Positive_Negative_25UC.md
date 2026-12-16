# Sơ Đồ Luồng Đi Workflow Positive / Negative (25 Use Case `UC01–UC25`)

**Quy ước vẽ chuẩn 2 luồng gộp trên 1 sơ đồ:**
- **Trục thẳng đứng ở giữa (Màu xanh lá):** Luồng **Positive** — từ `Bắt đầu` → qua các hình thoi kiểm tra theo nhánh **Đúng (Yes)** → lưu dữ liệu thành công → thông báo → `Kết thúc`.
- **Các nhánh rẽ ngang sang hai bên (Màu đỏ):** Luồng **Negative** — tại mỗi hình thoi điều kiện, kéo mũi tên **Sai / Negative 1..N** sang ô báo lỗi/chặn màu đỏ rồi kết thúc.
- **Thư mục chứa 25 ảnh PNG độ phân giải cao:** `docs/Workflows_25UC/` | **Xem gallery HTML:** `docs/Workflows_25UC/Index_25_Workflow.html`

## UC01 — Đăng nhập / Đăng ký
- **Tác nhân:** Khách hàng, Nhân viên (Thu ngân / Pha chế / Giao hàng), Quản lý, Admin | **Số luồng:** `1 Positive (Xanh)` + `4 Negative (Đỏ)`
- **Bảng SQL:** `users, customers, shift_assignments` | **Ánh xạ Test Case:** Auto: TC05–TC07, TC18–TC23 [Explicit], TC27, TC29 | Manual: M-UC01-01..02
- **Ảnh sơ đồ PNG:** [`UC01_Workflow.png`](Workflows_25UC/UC01_Workflow.png)

```mermaid
flowchart TD
    Start(["Bắt đầu: Mở Trang chủ → chọn Đăng nhập hoặc Đăng ký"])
    Start --> Step1["Nhập Email & Mật khẩu (hoặc thông tin Đăng ký thành viên mới) rồi gửi"]
    Step1 --> Cond1{"Thông tin đầy đủ & chưa trùng Email/SĐT đăng ký?"}
    Cond1 -- Sai / Negative 1 --> Err1["Báo lỗi: Yêu cầu nhập đủ hoặc Email/SĐT đã tồn tại (1a, 3a)"]
    Err1 --> End1(["Kết thúc - Không tạo / đăng nhập"])
    Cond1 -- Đúng --> Cond2{"Email & Mật khẩu khớp users / customers?"}
    Cond2 -- Sai / Negative 2 --> Err2["Báo lỗi: Tài khoản hoặc mật khẩu không chính xác (3b)"]
    Err2 --> End2(["Kết thúc - Từ chối đăng nhập"])
    Cond2 -- Đúng --> Cond3{"Tài khoản đang hoạt động (active = 1)?"}
    Cond3 -- Sai / Negative 3 --> Err3["Chặn đăng nhập & thông báo tài khoản bị khóa, liên hệ Quản lý (3c)"]
    Err3 --> End3(["Kết thúc - Tài khoản bị khóa"])
    Cond3 -- Đúng --> Cond4{"Quản lý hoặc NV đã Check-in đúng khung ca (ShiftGuard)?"}
    Cond4 -- Sai / Negative 4 --> Err4["Khóa POS/Bàn/Giao hàng/Đặt bàn → chuyển về /Attendance hoặc 403 (4a)"]
    Err4 --> End4(["Kết thúc - Yêu cầu chấm công"])
    Cond4 -- Đúng / Positive --> Save["Thiết lập Cookie Authentication & Session theo vai trò hợp lệ"]
    Save --> MsgOk["Điều hướng đúng màn hình: POS / Quầy Pha Chế / Shipper / Thực đơn"]
    MsgOk --> EndOk(["Kết thúc - Hoàn tất"])

    style Save fill:#d4edda,stroke:#28a745,color:#155724
    style MsgOk fill:#d4edda,stroke:#28a745,color:#155724
    style Err1 fill:#f8d7da,stroke:#dc3545,color:#721c24
    style Err2 fill:#f8d7da,stroke:#dc3545,color:#721c24
    style Err3 fill:#f8d7da,stroke:#dc3545,color:#721c24
    style Err4 fill:#f8d7da,stroke:#dc3545,color:#721c24
```

## UC02 — Quên mật khẩu (OTP Gmail)
- **Tác nhân:** Khách hàng, Nhân viên, Quản lý, Admin | **Số luồng:** `1 Positive (Xanh)` + `2 Negative (Đỏ)`
- **Bảng SQL:** `password_resets, users, customers` | **Ánh xạ Test Case:** Auto: TC30 | Manual: M-UC02-01, M-UC02-02
- **Ảnh sơ đồ PNG:** [`UC02_Workflow.png`](Workflows_25UC/UC02_Workflow.png)

```mermaid
flowchart TD
    Start(["Bắt đầu: Tại /Account/Login bấm Quên mật khẩu?"])
    Start --> Step1["Mở /Account/ForgotPassword (khóa LockedLoginEmail hoặc chọn tài khoản khác)"]
    Step1 --> Cond1{"Email không trống & tồn tại trong users/customers?"}
    Cond1 -- Sai / Negative 1 --> Err1["Báo lỗi: Vui lòng nhập Email hoặc Email không khớp tài khoản nào (4a)"]
    Err1 --> End1(["Kết thúc - Không gửi OTP"])
    Cond1 -- Đúng --> Step2["Vô hiệu OTP cũ, sinh OTP 6 số (10p), gửi Gmail SMTP → nhập tại ResetPassword"]
    Step2 --> Cond2{"Mã OTP đúng, chưa dùng (is_used=0) & còn hạn 10 phút?"}
    Cond2 -- Sai / Negative 2 --> Err2["Báo lỗi: Mã xác nhận không hợp lệ hoặc đã hết hạn (5a)"]
    Err2 --> End2(["Kết thúc - Không đổi mật khẩu"])
    Cond2 -- Đúng / Positive --> Save["Đánh dấu is_used = 1 trong password_resets & lưu mật khẩu mới"]
    Save --> MsgOk["Thông báo đặt lại mật khẩu thành công, đăng nhập bằng mật khẩu mới"]
    MsgOk --> EndOk(["Kết thúc - Hoàn tất"])

    style Save fill:#d4edda,stroke:#28a745,color:#155724
    style MsgOk fill:#d4edda,stroke:#28a745,color:#155724
    style Err1 fill:#f8d7da,stroke:#dc3545,color:#721c24
    style Err2 fill:#f8d7da,stroke:#dc3545,color:#721c24
```

## UC03 — Đổi mật khẩu
- **Tác nhân:** Khách hàng, Nhân viên, Quản lý | **Số luồng:** `1 Positive (Xanh)` + `2 Negative (Đỏ)`
- **Bảng SQL:** `users, customers` | **Ánh xạ Test Case:** Auto: TC31 | Manual: M-UC03-01, M-UC03-02
- **Ảnh sơ đồ PNG:** [`UC03_Workflow.png`](Workflows_25UC/UC03_Workflow.png)

```mermaid
flowchart TD
    Start(["Bắt đầu: Đã đăng nhập → chọn Đổi mật khẩu (/Account/ChangePassword)"])
    Start --> Step1["Nhập Mật khẩu hiện tại, Mật khẩu mới, Xác nhận mật khẩu mới → Lưu"]
    Step1 --> Cond1{"Mật khẩu hiện tại nhập đúng với CSDL?"}
    Cond1 -- Sai / Negative 1 --> Err1["Báo lỗi: Mật khẩu hiện tại không đúng (4a)"]
    Err1 --> End1(["Kết thúc - Giữ mật khẩu cũ"])
    Cond1 -- Đúng --> Cond2{"Mật khẩu mới & Xác nhận mật khẩu mới trùng khớp?"}
    Cond2 -- Sai / Negative 2 --> Err2["Báo lỗi: Mật khẩu xác nhận không trùng khớp, kiểm tra lại (4b)"]
    Err2 --> End2(["Kết thúc - Không cập nhật"])
    Cond2 -- Đúng / Positive --> Save["Mã hóa và cập nhật mật khẩu mới vào users / customers"]
    Save --> MsgOk["Hiện thông báo: Đổi mật khẩu thành công"]
    MsgOk --> EndOk(["Kết thúc - Hoàn tất"])

    style Save fill:#d4edda,stroke:#28a745,color:#155724
    style MsgOk fill:#d4edda,stroke:#28a745,color:#155724
    style Err1 fill:#f8d7da,stroke:#dc3545,color:#721c24
    style Err2 fill:#f8d7da,stroke:#dc3545,color:#721c24
```

## UC04 — Sửa thông tin cá nhân
- **Tác nhân:** Khách hàng, Nhân viên, Quản lý | **Số luồng:** `1 Positive (Xanh)` + `2 Negative (Đỏ)`
- **Bảng SQL:** `users, customers` | **Ánh xạ Test Case:** Auto: TC32 | Manual: M-UC04-01, M-UC04-02
- **Ảnh sơ đồ PNG:** [`UC04_Workflow.png`](Workflows_25UC/UC04_Workflow.png)

```mermaid
flowchart TD
    Start(["Bắt đầu: Đã đăng nhập → mở Thông tin cá nhân (/Account/Profile)"])
    Start --> Step1["Tải Họ tên, SĐT, Email (+ Ngày sinh, Địa chỉ); chỉnh sửa → bấm Cập nhật"]
    Step1 --> Cond1{"Các trường bắt buộc (Họ tên, SĐT) không bị bỏ trống?"}
    Cond1 -- Sai / Negative 1 --> Err1["Validate chặn submit: Vui lòng nhập đầy đủ trường bắt buộc (4a)"]
    Err1 --> End1(["Kết thúc - Không lưu DB"])
    Cond1 -- Đúng --> Cond2{"SĐT đúng định dạng & không trùng tài khoản khác?"}
    Cond2 -- Sai / Negative 2 --> Err2["Báo lỗi tại ô SĐT sai định dạng hoặc đã tồn tại (4a)"]
    Err2 --> End2(["Kết thúc - Yêu cầu nhập lại"])
    Cond2 -- Đúng / Positive --> Save["Lưu hồ sơ mới vào users / customers (Ngày sinh trống an toàn NULL)"]
    Save --> MsgOk["Hiện thông báo: Cập nhật thông tin cá nhân thành công"]
    MsgOk --> EndOk(["Kết thúc - Hoàn tất"])

    style Save fill:#d4edda,stroke:#28a745,color:#155724
    style MsgOk fill:#d4edda,stroke:#28a745,color:#155724
    style Err1 fill:#f8d7da,stroke:#dc3545,color:#721c24
    style Err2 fill:#f8d7da,stroke:#dc3545,color:#721c24
```

## UC05 — Tạo phiếu bán hàng / Đặt đồ uống
- **Tác nhân:** Nhân viên (Thu ngân/Quản lý trong ca), Khách hàng | **Số luồng:** `1 Positive (Xanh)` + `3 Negative (Đỏ)`
- **Bảng SQL:** `bills, bill_details, drinks, flash_sales, ingredients` | **Ánh xạ Test Case:** Auto: TC01–03, TC08–10, TC25–26, TC33 | Manual: M-UC05-01..03
- **Ảnh sơ đồ PNG:** [`UC05_Workflow.png`](Workflows_25UC/UC05_Workflow.png)

```mermaid
flowchart TD
    Start(["Bắt đầu: Mở POS (/Pos) hoặc Thực đơn Online (/CustomerOrder/Menu)"])
    Start --> Cond1{"Đã đăng nhập & nếu là NV phải đang trong ca ([RequireActiveShift])?"}
    Cond1 -- Sai / Negative 1 --> Err1["Khách chuyển /Login; NV ngoài ca chặn 403 / về /Attendance (1a)"]
    Err1 --> End1(["Kết thúc - Chưa đủ điều kiện"])
    Cond1 -- Đúng --> Step1["Chọn món (Size, Đường/Đá/Topping kho, Flash Sale), Voucher & hình thức nhận"]
    Step1 --> Cond2{"Đủ bàn (Tại quán) hoặc Địa chỉ/SĐT (Giao hàng GPS)?"}
    Cond2 -- Sai / Negative 2 --> Err2["Cảnh báo thiếu bàn hoặc thiếu địa chỉ/SĐT giao hàng (2a)"]
    Err2 --> End2(["Kết thúc - Bổ sung thông tin"])
    Cond2 -- Đúng --> Cond3{"Giỏ hàng có món & tồn kho nguyên liệu đủ định lượng?"}
    Cond3 -- Sai / Negative 3 --> Err3["Chặn chốt đơn & báo rõ nguyên liệu thiếu, không âm kho (4a)"]
    Err3 --> End3(["Kết thúc - Không tạo phiếu"])
    Cond3 -- Đúng / Positive --> Save["Lưu bills/bill_details (CHO_PHA); DA_TT tự trừ kho, cộng điểm & giải phóng bàn"]
    Save --> MsgOk["Đẩy đơn xuống Quầy Pha Chế & mở hộp thoại In hóa đơn K80"]
    MsgOk --> EndOk(["Kết thúc - Hoàn tất"])

    style Save fill:#d4edda,stroke:#28a745,color:#155724
    style MsgOk fill:#d4edda,stroke:#28a745,color:#155724
    style Err1 fill:#f8d7da,stroke:#dc3545,color:#721c24
    style Err2 fill:#f8d7da,stroke:#dc3545,color:#721c24
    style Err3 fill:#f8d7da,stroke:#dc3545,color:#721c24
```

## UC06 — Xử lý & Sửa phiếu bán hàng / Pha chế
- **Tác nhân:** Thu ngân, Pha chế, Quản lý | **Số luồng:** `1 Positive (Xanh)` + `3 Negative (Đỏ)`
- **Bảng SQL:** `bills, bill_details, ingredients, recipes` | **Ánh xạ Test Case:** Auto: TC34 | Manual: M-UC06-01, M-UC06-02
- **Ảnh sơ đồ PNG:** [`UC06_Workflow.png`](Workflows_25UC/UC06_Workflow.png)

```mermaid
flowchart TD
    Start(["Bắt đầu: Mở /Pos?tab=orders → chọn Xử lý đơn / BaristaBoard"])
    Start --> Cond1{"Nhân viên đang trong ca làm việc ([RequireActiveShift]) hoặc Quản lý?"}
    Cond1 -- Sai / Negative 1 --> Err1["Server trả HTTP 403 '[NGOÀI CA LÀM VIỆC]' & chặn sửa đổi (1a)"]
    Err1 --> End1(["Kết thúc - Không có quyền"])
    Cond1 -- Đúng --> Cond2{"Phiếu chưa thanh toán DA_TT và chưa bị hủy?"}
    Cond2 -- Sai / Negative 2 --> Err2["Khóa chỉnh sửa, không cho sửa lại phiếu đã DA_TT hoặc đã hủy (2a)"]
    Err2 --> End2(["Kết thúc - Không thể sửa"])
    Cond2 -- Đúng --> Step1["Tiếp nhận CHO_PHA → BaristaBoard (DANG_PHA → DA_XONG) hoặc sửa món/voucher"]
    Step1 --> Cond3{"Tồn kho nguyên liệu đáp ứng đủ công thức khi chốt?"}
    Cond3 -- Sai / Negative 3 --> Err3["Rollback giao dịch thanh toán & giữ nguyên dữ liệu cũ (4a)"]
    Err3 --> End3(["Kết thúc - Thiếu nguyên liệu"])
    Cond3 -- Đúng / Positive --> Save["Cập nhật bills DA_TT, tự động trừ kho, cộng điểm & giải phóng bàn"]
    Save --> MsgOk["Đồng bộ trạng thái hoàn tất & In hóa đơn K80 qua iframe"]
    MsgOk --> EndOk(["Kết thúc - Hoàn tất"])

    style Save fill:#d4edda,stroke:#28a745,color:#155724
    style MsgOk fill:#d4edda,stroke:#28a745,color:#155724
    style Err1 fill:#f8d7da,stroke:#dc3545,color:#721c24
    style Err2 fill:#f8d7da,stroke:#dc3545,color:#721c24
    style Err3 fill:#f8d7da,stroke:#dc3545,color:#721c24
```

## UC07 — Xem phiếu bán hàng & In hóa đơn K80
- **Tác nhân:** Nhân viên, Quản lý, Khách hàng | **Số luồng:** `1 Positive (Xanh)` + `2 Negative (Đỏ)`
- **Bảng SQL:** `bills, bill_details, customers` | **Ánh xạ Test Case:** Auto: TC35, TC54 | Manual: M-UC07-01, M-UC07-02
- **Ảnh sơ đồ PNG:** [`UC07_Workflow.png`](Workflows_25UC/UC07_Workflow.png)

```mermaid
flowchart TD
    Start(["Bắt đầu: Vào /BillManage, /Pos hoặc /CustomerOrder/MyOrders chọn hóa đơn"])
    Start --> Cond1{"Hóa đơn tồn tại trong cơ sở dữ liệu?"}
    Cond1 -- Sai / Negative 1 --> Err1["Thông báo không tìm thấy mã hóa đơn trong hệ thống (1a)"]
    Err1 --> End1(["Kết thúc - Dừng tra cứu"])
    Cond1 -- Đúng --> Cond2{"Đúng quyền xem (NV/QL hoặc Khách xem chính đơn mình)?"}
    Cond2 -- Sai / Negative 2 --> Err2["Từ chối Khách xem chéo hóa đơn người khác (403/404) (1a)"]
    Err2 --> End2(["Kết thúc - Chặn truy cập"])
    Cond2 -- Đúng / Positive --> Save["Truy xuất bills, bill_details, thông tin bàn/địa chỉ giao & phí ship"]
    Save --> MsgOk["Hiển thị chi tiết & mở In Hóa Đơn K80 qua iframe chuẩn khổ 80mm"]
    MsgOk --> EndOk(["Kết thúc - Hoàn tất"])

    style Save fill:#d4edda,stroke:#28a745,color:#155724
    style MsgOk fill:#d4edda,stroke:#28a745,color:#155724
    style Err1 fill:#f8d7da,stroke:#dc3545,color:#721c24
    style Err2 fill:#f8d7da,stroke:#dc3545,color:#721c24
```

## UC08 — Quản lý sơ đồ bàn
- **Tác nhân:** Nhân viên (Thu ngân, Pha chế), Quản lý | **Số luồng:** `1 Positive (Xanh)` + `3 Negative (Đỏ)`
- **Bảng SQL:** `dining_tables, bills` | **Ánh xạ Test Case:** Auto: TC36 | Manual: M-UC08-01, M-UC08-02
- **Ảnh sơ đồ PNG:** [`UC08_Workflow.png`](Workflows_25UC/UC08_Workflow.png)

```mermaid
flowchart TD
    Start(["Bắt đầu: Nhân viên mở sơ đồ bàn (/Table)"])
    Start --> Cond1{"Vai trò Thu ngân/Quản lý (không phải Pha chế chỉ xem)?"}
    Cond1 -- Sai / Negative 1 --> Err1["Pha chế bị ẩn Mở bàn/POS/Trả bàn, chỉ xem & về Quầy Pha Chế"]
    Err1 --> End1(["Kết thúc - Chỉ xem trạng thái"])
    Cond1 -- Đúng --> Cond2{"Khi xếp khách: Bàn Trống hoặc Đã đặt trước đúng tên?"}
    Cond2 -- Sai / Negative 2 --> Err2["Cảnh báo: Bàn này đang phục vụ khách, chọn bàn trống khác (3a)"]
    Err2 --> End2(["Kết thúc - Giữ trạng thái bàn"])
    Cond2 -- Đúng --> Cond3{"Khi Trả bàn về Trống: Phiếu của bàn đã thanh toán xong?"}
    Cond3 -- Sai / Negative 3 --> Err3["Chặn thao tác: Bàn còn phiếu chưa thanh toán, hãy thu tiền trước (5a)"]
    Err3 --> End3(["Kết thúc - Chưa cho trả bàn"])
    Cond3 -- Đúng / Positive --> Save["Cập nhật dining_tables ('Đang phục vụ' khi mở POS hoặc 'Trống' khi trả)"]
    Save --> MsgOk["Làm mới sơ đồ bàn đồng bộ với phiếu POS tương ứng"]
    MsgOk --> EndOk(["Kết thúc - Hoàn tất"])

    style Save fill:#d4edda,stroke:#28a745,color:#155724
    style MsgOk fill:#d4edda,stroke:#28a745,color:#155724
    style Err1 fill:#f8d7da,stroke:#dc3545,color:#721c24
    style Err2 fill:#f8d7da,stroke:#dc3545,color:#721c24
    style Err3 fill:#f8d7da,stroke:#dc3545,color:#721c24
```

## UC09 — Quản lý đặt bàn / Đặt bàn trước
- **Tác nhân:** Khách hàng, Nhân viên, Quản lý | **Số luồng:** `1 Positive (Xanh)` + `3 Negative (Đỏ)`
- **Bảng SQL:** `reservations, dining_tables` | **Ánh xạ Test Case:** Auto: TC04, TC11, TC24, TC37 | Manual: M-UC09-01, M-UC09-02
- **Ảnh sơ đồ PNG:** [`UC09_Workflow.png`](Workflows_25UC/UC09_Workflow.png)

```mermaid
flowchart TD
    Start(["Bắt đầu: Mở Đặt bàn online (/Reservation/Book) hoặc Quản lý (/Reservation/Manage)"])
    Start --> Cond1{"Nếu Nhân viên tiếp nhận đặt bàn: đang trong ca làm việc?"}
    Cond1 -- Sai / Negative 1 --> Err1["Chặn quyền truy cập & tự điều hướng về trang /Attendance (1a)"]
    Err1 --> End1(["Kết thúc - Ngoài ca trực"])
    Cond1 -- Đúng --> Step1["Nhập Tên, SĐT, Giờ đến, Số khách, Chọn bàn & gửi yêu cầu"]
    Step1 --> Cond2{"Số khách ≤ sức chứa bàn & không trùng khung giờ +/- 2h?"}
    Cond2 -- Sai / Negative 2 --> Err2["Cảnh báo vượt số chỗ hoặc trùng giờ đặt, yêu cầu chọn bàn khác (2a)"]
    Err2 --> End2(["Kết thúc - Không lưu đặt bàn"])
    Cond2 -- Đúng --> Cond3{"Khách đến nhận bàn kịp (trước khi tự hủy quá hạn 30p)?"}
    Cond3 -- Sai / Negative 3 --> Err3["BookingBackgroundService tự động chuyển đơn sang Hủy & mở bàn Trống"]
    Err3 --> End3(["Kết thúc - Tự hủy quá hạn"])
    Cond3 -- Đúng / Positive --> Save["Lưu reservations (da_dat → da_nhan) & gắn active_reservation_id lên bàn"]
    Save --> MsgOk["Bàn chuyển Đặt trước; khi mở POS tự điền Tên/SĐT khách lên K80"]
    MsgOk --> EndOk(["Kết thúc - Hoàn tất"])

    style Save fill:#d4edda,stroke:#28a745,color:#155724
    style MsgOk fill:#d4edda,stroke:#28a745,color:#155724
    style Err1 fill:#f8d7da,stroke:#dc3545,color:#721c24
    style Err2 fill:#f8d7da,stroke:#dc3545,color:#721c24
    style Err3 fill:#f8d7da,stroke:#dc3545,color:#721c24
```

## UC10 — Quản lý chấm công (QR Động & AI FaceID)
- **Tác nhân:** Nhân viên, Quản lý | **Số luồng:** `1 Positive (Xanh)` + `3 Negative (Đỏ)`
- **Bảng SQL:** `shifts, shift_assignments, shift_swap_requests, users` | **Ánh xạ Test Case:** Auto: TC38 | Manual: M-UC10-01, M-UC10-02
- **Ảnh sơ đồ PNG:** [`UC10_Workflow.png`](Workflows_25UC/UC10_Workflow.png)

```mermaid
flowchart TD
    Start(["Bắt đầu: QL mở QrKiosk/FaceKiosk; NV mở /Attendance quét QR hoặc FaceID"])
    Start --> Cond1{"Quyền phát QR động / Hub SignalR / xếp ca tháng là Quản lý?"}
    Cond1 -- Sai / Negative 1 --> Err1["Ẩn trên giao diện và backend trả HTTP 403 Forbidden (2a)"]
    Err1 --> End1(["Kết thúc - Không đủ quyền"])
    Cond1 -- Đúng --> Step1["Bật Camera trực tiếp quét /q?t=[token] (cấm tải ảnh) hoặc FaceID 360°"]
    Step1 --> Cond2{"QR còn hạn 12s & IsUsed=false (hoặc FaceID khớp user)?"}
    Cond2 -- Sai / Negative 2 --> Err2["Báo lỗi: Mã QR hết hạn (quá 12s), đã dùng hoặc mặt giả mạo (3a)"]
    Err2 --> End2(["Kết thúc - Không ghi công"])
    Cond2 -- Đúng --> Cond3{"NV có ca trong khung giờ hiện tại / đổi ca không trùng?"}
    Cond3 -- Sai / Negative 3 --> Err3["Từ chối điểm danh ngoài ca hoặc chặn duyệt đổi ca trùng/thiếu lý do (4a,4b)"]
    Err3 --> End3(["Kết thúc - Giữ khóa POS"])
    Cond3 -- Đúng / Positive --> Save["Ghi shift_assignments (IsUsed=true) & phát SignalR 'RotateQrNow' ('Ting')"]
    Save --> MsgOk["Hiện thông báo điểm danh thành công & mở khóa vào POS/Nghiệp vụ"]
    MsgOk --> EndOk(["Kết thúc - Hoàn tất"])

    style Save fill:#d4edda,stroke:#28a745,color:#155724
    style MsgOk fill:#d4edda,stroke:#28a745,color:#155724
    style Err1 fill:#f8d7da,stroke:#dc3545,color:#721c24
    style Err2 fill:#f8d7da,stroke:#dc3545,color:#721c24
    style Err3 fill:#f8d7da,stroke:#dc3545,color:#721c24
```

## UC11 — Quản lý nhân viên
- **Tác nhân:** Quản lý, Admin | **Số luồng:** `1 Positive (Xanh)` + `2 Negative (Đỏ)`
- **Bảng SQL:** `users` | **Ánh xạ Test Case:** Auto: TC39 | Manual: M-UC11-01, M-UC11-02
- **Ảnh sơ đồ PNG:** [`UC11_Workflow.png`](Workflows_25UC/UC11_Workflow.png)

```mermaid
flowchart TD
    Start(["Bắt đầu: Quản lý / Admin đăng nhập & mở Quản lý Nhân viên (/Staff)"])
    Start --> Step1["Thêm/Sửa theo Mã NV, Họ tên, Email, SĐT, 5 Vai trò, Lương, Ngày sinh"]
    Step1 --> Cond1{"Đầy đủ trường bắt buộc (Họ tên, Email, SĐT)?"}
    Cond1 -- Sai / Negative 1 --> Err1["Cảnh báo kiểm tra lại trường bắt buộc bị bỏ trống (3b)"]
    Err1 --> End1(["Kết thúc - Không lưu NV"])
    Cond1 -- Đúng --> Cond2{"Mã NV (code), Email và SĐT không trùng trong bảng users?"}
    Cond2 -- Sai / Negative 2 --> Err2["Báo lỗi trùng Mã NV / Email / SĐT và yêu cầu nhập lại (3a)"]
    Err2 --> End2(["Kết thúc - Tránh trùng dữ liệu"])
    Cond2 -- Đúng / Positive --> Save["Lưu hồ sơ & salary_rate/active vào bảng users (ngày sinh trống → DBNull.Value)"]
    Save --> MsgOk["Cập nhật danh sách nhân sự nội bộ thành công"]
    MsgOk --> EndOk(["Kết thúc - Hoàn tất"])

    style Save fill:#d4edda,stroke:#28a745,color:#155724
    style MsgOk fill:#d4edda,stroke:#28a745,color:#155724
    style Err1 fill:#f8d7da,stroke:#dc3545,color:#721c24
    style Err2 fill:#f8d7da,stroke:#dc3545,color:#721c24
```

## UC12 — Quản lý loại đồ uống
- **Tác nhân:** Quản lý | **Số luồng:** `1 Positive (Xanh)` + `2 Negative (Đỏ)`
- **Bảng SQL:** `categories, drinks` | **Ánh xạ Test Case:** Auto: TC40 | Manual: M-UC12-01, M-UC12-02
- **Ảnh sơ đồ PNG:** [`UC12_Workflow.png`](Workflows_25UC/UC12_Workflow.png)

```mermaid
flowchart TD
    Start(["Bắt đầu: Quản lý đăng nhập & chọn Quản lý loại đồ uống (/Category)"])
    Start --> Step1["Xem bảng danh mục; chọn Thêm mới / Chỉnh sửa / Xóa loại đồ uống"]
    Step1 --> Cond1{"Tên loại đồ uống không bỏ trống và không trùng lặp?"}
    Cond1 -- Sai / Negative 1 --> Err1["Báo lỗi: Tên loại đồ uống không được để trống hoặc đã tồn tại (3a)"]
    Err1 --> End1(["Kết thúc - Không lưu DB"])
    Cond1 -- Đúng --> Cond2{"Nếu Xóa: danh mục hiện không chứa món đồ uống trực thuộc?"}
    Cond2 -- Sai / Negative 2 --> Err2["Chặn xóa: Không thể xóa loại đồ uống vì đang có đồ uống trực thuộc (3b)"]
    Err2 --> End2(["Kết thúc - Bảo vệ khóa ngoại"])
    Cond2 -- Đúng / Positive --> Save["Thực thi Thêm / Cập nhật / Xóa danh mục vào bảng categories"]
    Save --> MsgOk["Hiện thông báo thành công & làm mới danh mục Thực đơn"]
    MsgOk --> EndOk(["Kết thúc - Hoàn tất"])

    style Save fill:#d4edda,stroke:#28a745,color:#155724
    style MsgOk fill:#d4edda,stroke:#28a745,color:#155724
    style Err1 fill:#f8d7da,stroke:#dc3545,color:#721c24
    style Err2 fill:#f8d7da,stroke:#dc3545,color:#721c24
```

## UC13 — Quản lý đồ uống
- **Tác nhân:** Quản lý | **Số luồng:** `1 Positive (Xanh)` + `2 Negative (Đỏ)`
- **Bảng SQL:** `drinks, categories, bill_details, reviews` | **Ánh xạ Test Case:** Auto: TC41 | Manual: M-UC13-01..03
- **Ảnh sơ đồ PNG:** [`UC13_Workflow.png`](Workflows_25UC/UC13_Workflow.png)

```mermaid
flowchart TD
    Start(["Bắt đầu: Quản lý mở Quản lý đồ uống (/Drink)"])
    Start --> Step1["Nhập Tên món, Loại, Đơn giá, Ảnh, Trạng thái (hoặc chọn Xóa món) → Lưu"]
    Step1 --> Cond1{"Đơn giá lớn hơn 0, đúng định dạng (và tên không trùng loại / ảnh ≤5MB)?"}
    Cond1 -- Sai / Negative 1 --> Err1["Báo lỗi: Đơn giá phải là số dương hợp lệ / sai định dạng (4a)"]
    Err1 --> End1(["Kết thúc - Từ chối lưu"])
    Cond1 -- Đúng --> Cond2{"Nếu Xóa: món đồ uống chưa từng phát sinh trong hóa đơn?"}
    Cond2 -- Sai / Negative 2 --> Err2["Không xóa vật lý; đề xuất/chuyển sang 'Ngừng bán' giữ lịch sử hóa đơn (4b)"]
    Err2 --> End2(["Kết thúc - Xóa mềm an toàn"])
    Cond2 -- Đúng / Positive --> Save["Lưu thông tin & trạng thái (Đang bán / Ngừng bán) vào bảng drinks"]
    Save --> MsgOk["Cập nhật danh sách & đồng bộ ngay sang POS và Thực đơn khách"]
    MsgOk --> EndOk(["Kết thúc - Hoàn tất"])

    style Save fill:#d4edda,stroke:#28a745,color:#155724
    style MsgOk fill:#d4edda,stroke:#28a745,color:#155724
    style Err1 fill:#f8d7da,stroke:#dc3545,color:#721c24
    style Err2 fill:#f8d7da,stroke:#dc3545,color:#721c24
```

## UC14 — Quản lý hóa đơn
- **Tác nhân:** Quản lý | **Số luồng:** `1 Positive (Xanh)` + `2 Negative (Đỏ)`
- **Bảng SQL:** `bills, bill_details, users` | **Ánh xạ Test Case:** Auto: TC42 | Manual: M-UC14-01, M-UC14-02
- **Ảnh sơ đồ PNG:** [`UC14_Workflow.png`](Workflows_25UC/UC14_Workflow.png)

```mermaid
flowchart TD
    Start(["Bắt đầu: Quản lý mở Quản lý hóa đơn (/Bill)"])
    Start --> Step1["Lọc theo Từ ngày - Đến ngày, Nhân viên lập hoặc tìm Mã hóa đơn"]
    Step1 --> Cond1{"Điều kiện lọc hợp lệ (Từ ngày ≤ Đến ngày)?"}
    Cond1 -- Sai / Negative 1 --> Err1["Cảnh báo điều kiện lọc không hợp lệ, không phát sinh lỗi 500"]
    Err1 --> End1(["Kết thúc - Kiểm tra lại lọc"])
    Cond1 -- Đúng --> Cond2{"Tìm thấy hóa đơn phù hợp với điều kiện tra cứu?"}
    Cond2 -- Sai / Negative 2 --> Err2["Hiện thông báo: Không tìm thấy hóa đơn phù hợp với điều kiện tra cứu (3a)"]
    Err2 --> End2(["Kết thúc - Bảng rỗng an toàn"])
    Cond2 -- Đúng / Positive --> Save["Truy xuất danh sách & chi tiết bills + bill_details theo thời gian mới nhất"]
    Save --> MsgOk["Hiển thị đầy đủ mặt hàng, số lượng, đơn giá và tổng tiền hóa đơn"]
    MsgOk --> EndOk(["Kết thúc - Hoàn tất"])

    style Save fill:#d4edda,stroke:#28a745,color:#155724
    style MsgOk fill:#d4edda,stroke:#28a745,color:#155724
    style Err1 fill:#f8d7da,stroke:#dc3545,color:#721c24
    style Err2 fill:#f8d7da,stroke:#dc3545,color:#721c24
```

## UC15 — Báo cáo thống kê & Lãi/Lỗ
- **Tác nhân:** Quản lý | **Số luồng:** `1 Positive (Xanh)` + `3 Negative (Đỏ)`
- **Bảng SQL:** `bills, stock_transactions, operating_expenses, payrolls` | **Ánh xạ Test Case:** Auto: TC43 | Manual: M-UC15-01, M-UC15-02
- **Ảnh sơ đồ PNG:** [`UC15_Workflow.png`](Workflows_25UC/UC15_Workflow.png)

```mermaid
flowchart TD
    Start(["Bắt đầu: Truy cập mục Báo cáo Thống kê (/Report)"])
    Start --> Cond1{"Tài khoản có quyền Quản lý (/Report chặn Nhân viên/Khách)?"}
    Cond1 -- Sai / Negative 1 --> Err1["Chặn truy cập HTTP 403 bảo mật số liệu tài chính nội bộ"]
    Err1 --> End1(["Kết thúc - Không đủ quyền"])
    Cond1 -- Đúng --> Step1["Chọn kỳ thống kê (Hôm nay, 7 ngày, Tháng, Năm hoặc Tùy chỉnh)"]
    Step1 --> Cond2{"Khoảng thời gian hợp lệ (Từ ngày ≤ Đến ngày)?"}
    Cond2 -- Sai / Negative 2 --> Err2["Báo lỗi khoảng thời gian không hợp lệ, yêu cầu chọn lại (1a)"]
    Err2 --> End2(["Kết thúc - Kỳ lọc sai"])
    Cond2 -- Đúng --> Cond3{"Trong kỳ có phát sinh doanh thu / chi phí nhập kho & bảo trì?"}
    Cond3 -- Sai / Negative 3 --> Err3["Hiển thị 0đ & thông báo 'Chưa có dữ liệu bán hàng trong kỳ' (2a)"]
    Err3 --> End3(["Kết thúc - Báo cáo 0đ"])
    Cond3 -- Đúng / Positive --> Save["Chạy 7 Stored Procedure + đọc stock_transactions & operating_expenses"]
    Save --> MsgOk["Xuất KPI, 4 biểu đồ Chart.js & bảng Doanh thu - Chi phí - Lợi nhuận ròng"]
    MsgOk --> EndOk(["Kết thúc - Hoàn tất"])

    style Save fill:#d4edda,stroke:#28a745,color:#155724
    style MsgOk fill:#d4edda,stroke:#28a745,color:#155724
    style Err1 fill:#f8d7da,stroke:#dc3545,color:#721c24
    style Err2 fill:#f8d7da,stroke:#dc3545,color:#721c24
    style Err3 fill:#f8d7da,stroke:#dc3545,color:#721c24
```

## UC16 — Quản lý kho (Nguyên liệu / Pha chế)
- **Tác nhân:** Quản lý | **Số luồng:** `1 Positive (Xanh)` + `3 Negative (Đỏ)`
- **Bảng SQL:** `ingredients, stock_transactions, suppliers, recipes` | **Ánh xạ Test Case:** Auto: TC44 | Manual: M-UC16-01..03
- **Ảnh sơ đồ PNG:** [`UC16_Workflow.png`](Workflows_25UC/UC16_Workflow.png)

```mermaid
flowchart TD
    Start(["Bắt đầu: Quản lý mở Quản lý Kho nguyên liệu (/Ingredient)"])
    Start --> Step1["Bấm Nhập kho (tự nạp import_price, tính Thành tiền) hoặc Xuất kho"]
    Step1 --> Cond1{"Số lượng nhập / xuất kho lớn hơn 0?"}
    Cond1 -- Sai / Negative 1 --> Err1["Báo lỗi dữ liệu số lượng không hợp lệ ≤ 0 (2a)"]
    Err1 --> End1(["Kết thúc - Không ghi phiếu"])
    Cond1 -- Đúng --> Cond2{"Nếu Nhập kho: đã chọn Nhà cung cấp từ danh sách (suppliers)?"}
    Cond2 -- Sai / Negative 2 --> Err2["Chặn lưu phiếu nhập kho & yêu cầu chọn Nhà cung cấp (3a)"]
    Err2 --> End2(["Kết thúc - Thiếu đối tác NCC"])
    Cond2 -- Đúng --> Cond3{"Nếu Xuất kho / Bán hàng: số lượng xuất ≤ tồn kho hiện tại?"}
    Cond3 -- Sai / Negative 3 --> Err3["Chặn giao dịch & báo thiếu nguyên liệu, ngăn âm kho (4a)"]
    Err3 --> End3(["Kết thúc - Rollback kho"])
    Cond3 -- Đúng / Positive --> Save["Cập nhật stock_qty, import_price & stock_transactions trong Transaction"]
    Save --> MsgOk["Cập nhật tồn kho đồng bộ & cảnh báo nguyên liệu sắp hết (≤ min_stock)"]
    MsgOk --> EndOk(["Kết thúc - Hoàn tất"])

    style Save fill:#d4edda,stroke:#28a745,color:#155724
    style MsgOk fill:#d4edda,stroke:#28a745,color:#155724
    style Err1 fill:#f8d7da,stroke:#dc3545,color:#721c24
    style Err2 fill:#f8d7da,stroke:#dc3545,color:#721c24
    style Err3 fill:#f8d7da,stroke:#dc3545,color:#721c24
```

## UC17 — Quản lý công thức pha chế
- **Tác nhân:** Quản lý | **Số luồng:** `1 Positive (Xanh)` + `2 Negative (Đỏ)`
- **Bảng SQL:** `recipes, drinks, ingredients` | **Ánh xạ Test Case:** Auto: TC45 | Manual: M-UC17-01, M-UC17-02
- **Ảnh sơ đồ PNG:** [`UC17_Workflow.png`](Workflows_25UC/UC17_Workflow.png)

```mermaid
flowchart TD
    Start(["Bắt đầu: Quản lý mở Quản lý công thức pha chế (/Recipe)"])
    Start --> Step1["Chọn món, chọn nguyên liệu kho, nhập định lượng chuẩn & ghi chú → Lưu"]
    Step1 --> Cond1{"Định lượng tiêu hao nguyên liệu lớn hơn 0?"}
    Cond1 -- Sai / Negative 1 --> Err1["Báo lỗi: Định lượng nguyên liệu phải lớn hơn 0 (3a)"]
    Err1 --> End1(["Kết thúc - Không lưu công thức"])
    Cond1 -- Đúng --> Cond2{"Không bị trùng lặp nguyên liệu trong cùng 1 công thức món?"}
    Cond2 -- Sai / Negative 2 --> Err2["Cảnh báo nguyên liệu đã tồn tại trong thành phần & nhắc gộp định lượng (3b)"]
    Err2 --> End2(["Kết thúc - Tránh trùng thành phần"])
    Cond2 -- Đúng / Positive --> Save["Lưu công thức định lượng chuẩn của món vào bảng recipes"]
    Save --> MsgOk["Hiện 'Lưu công thức pha chế thành công' & áp dụng trừ kho UC16"]
    MsgOk --> EndOk(["Kết thúc - Hoàn tất"])

    style Save fill:#d4edda,stroke:#28a745,color:#155724
    style MsgOk fill:#d4edda,stroke:#28a745,color:#155724
    style Err1 fill:#f8d7da,stroke:#dc3545,color:#721c24
    style Err2 fill:#f8d7da,stroke:#dc3545,color:#721c24
```

## UC18 — Khuyến mãi & Khách hàng thân thiết
- **Tác nhân:** Quản lý, Khách hàng | **Số luồng:** `1 Positive (Xanh)` + `3 Negative (Đỏ)`
- **Bảng SQL:** `promotions, flash_sales, customers, point_histories` | **Ánh xạ Test Case:** Auto: TC46, TC55 | Manual: M-UC18-01, M-UC18-02
- **Ảnh sơ đồ PNG:** [`UC18_Workflow.png`](Workflows_25UC/UC18_Workflow.png)

```mermaid
flowchart TD
    Start(["Bắt đầu: Quản lý vào /Promotion hoặc Khách vào Điểm tích lũy (/Customer/Points)"])
    Start --> Step1["QL Thêm/Sửa Voucher, Flash Sale, Khách & điểm; Khách xem điểm/hạng"]
    Step1 --> Cond1{"Mã khuyến mãi (code) và SĐT / Email khách không bị trùng?"}
    Cond1 -- Sai / Negative 1 --> Err1["Báo lỗi: Mã giảm giá hoặc thông tin khách hàng đã tồn tại (2a)"]
    Err1 --> End1(["Kết thúc - Trùng dữ liệu"])
    Cond1 -- Đúng --> Cond2{"Giá trị giảm lớn hơn 0 (và ≤ 100% với giảm theo %)?"}
    Cond2 -- Sai / Negative 2 --> Err2["Báo lỗi giá trị giảm không hợp lệ & yêu cầu kiểm tra lại (2b)"]
    Err2 --> End2(["Kết thúc - Sai giá trị giảm"])
    Cond2 -- Đúng --> Cond3{"Ngày kết thúc khuyến mãi ≥ Ngày bắt đầu?"}
    Cond3 -- Sai / Negative 3 --> Err3["Cảnh báo: Thời gian áp dụng khuyến mãi không hợp lệ (2c)"]
    Err3 --> End3(["Kết thúc - Sai mốc thời gian"])
    Cond3 -- Đúng / Positive --> Save["Lưu promotions, flash_sales, customers & point_histories (10k = 1 điểm, 4 hạng)"]
    Save --> MsgOk["Đồng bộ POS/Online & hiển thị điểm, hạng, lịch sử điểm cho Khách"]
    MsgOk --> EndOk(["Kết thúc - Hoàn tất"])

    style Save fill:#d4edda,stroke:#28a745,color:#155724
    style MsgOk fill:#d4edda,stroke:#28a745,color:#155724
    style Err1 fill:#f8d7da,stroke:#dc3545,color:#721c24
    style Err2 fill:#f8d7da,stroke:#dc3545,color:#721c24
    style Err3 fill:#f8d7da,stroke:#dc3545,color:#721c24
```

## UC19 — Quản lý bảng lương nhân viên
- **Tác nhân:** Admin (Chủ quán), Quản lý, Nhân viên | **Số luồng:** `1 Positive (Xanh)` + `3 Negative (Đỏ)`
- **Bảng SQL:** `salary_rules, payrolls, payroll_items, operating_expenses` | **Ánh xạ Test Case:** Auto: TC47 | Manual: M-UC19-01, M-UC19-02
- **Ảnh sơ đồ PNG:** [`UC19_Workflow.png`](Workflows_25UC/UC19_Workflow.png)

```mermaid
flowchart TD
    Start(["Bắt đầu: Mở Quản lý Bảng lương (/Payroll) hoặc Lương của tôi (/Payroll/MySalary)"])
    Start --> Cond1{"Đúng quyền thao tác (chỉ Admin mới được chi trả bảng lương)?"}
    Cond1 -- Sai / Negative 1 --> Err1["Trả HTTP 403 AccessDenied khi Quản lý / NV vào duyệt chi trả /Payroll"]
    Err1 --> End1(["Kết thúc - Chặn phân quyền"])
    Cond1 -- Đúng --> Step1["Cấu hình salary_rules (10p, 26 công, 1.5x) & bấm Tính lương tự động"]
    Step1 --> Cond2{"Trong tháng đã có dữ liệu chấm công (shift_assignments)?"}
    Cond2 -- Sai / Negative 2 --> Err2["Hiển thị an toàn 0 giờ công cho nhân viên chưa chấm công (2a)"]
    Err2 --> End2(["Kết thúc - Không có giờ công"])
    Cond2 -- Đúng --> Cond3{"Khoản thưởng (bonus) / phạt (deduction) nhập ≥ 0 đúng định dạng?"}
    Cond3 -- Sai / Negative 3 --> Err3["Từ chối lưu thưởng/phạt âm hoặc sai định dạng số & cảnh báo (3a)"]
    Err3 --> End3(["Kết thúc - Dữ liệu lương sai"])
    Cond3 -- Đúng / Positive --> Save["4 bước lương → Admin chốt DA_CHI_TRA, khóa sổ & ghi operating_expenses"]
    Save --> MsgOk["Đồng bộ chi phí sang UC15; NV xem công & thực lĩnh tại /Payroll/MySalary"]
    MsgOk --> EndOk(["Kết thúc - Hoàn tất"])

    style Save fill:#d4edda,stroke:#28a745,color:#155724
    style MsgOk fill:#d4edda,stroke:#28a745,color:#155724
    style Err1 fill:#f8d7da,stroke:#dc3545,color:#721c24
    style Err2 fill:#f8d7da,stroke:#dc3545,color:#721c24
    style Err3 fill:#f8d7da,stroke:#dc3545,color:#721c24
```

## UC20 — Thanh toán VietQR động & SignalR
- **Tác nhân:** Khách hàng, Nhân viên, Quản lý | **Số luồng:** `1 Positive (Xanh)` + `2 Negative (Đỏ)`
- **Bảng SQL:** `bills, ingredients, customers` | **Ánh xạ Test Case:** Auto: TC48 | Manual: M-UC20-01, M-UC20-02
- **Ảnh sơ đồ PNG:** [`UC20_Workflow.png`](Workflows_25UC/UC20_Workflow.png)

```mermaid
flowchart TD
    Start(["Bắt đầu: Tại POS (NV trong ca) hoặc Đặt món Online chọn Thanh toán VietQR"])
    Start --> Step1["Chạy ValidateBeforePay & gọi VietQR API tạo QR Napas247 chứa STK, tiền, mã HD"]
    Step1 --> Cond1{"Kết nối VietQR API sinh ảnh QR thành công?"}
    Cond1 -- Sai / Negative 1 --> Err1["Fallback hiển thị STK, Số tiền & Nội dung CK bằng chữ để chuyển thủ công (2a)"]
    Err1 --> End1(["Kết thúc - Chuyển khoản thủ công"])
    Cond1 -- Đúng --> Step2["Đẩy ảnh QR SignalR lên Màn hình phụ (/POS/CustomerDisplay) cho khách quét"]
    Step2 --> Cond2{"Khách chuyển khoản xong & Thu ngân bấm 'Đã Nhận Tiền'?"}
    Cond2 -- Sai / Negative 2 --> Err2["Đóng modal VietQR nếu khách chưa CK hoặc chuyển sang Tiền mặt (4a)"]
    Err2 --> End2(["Kết thúc - Chưa chốt VietQR"])
    Cond2 -- Đúng / Positive --> Save["Lưu CHUYEN_KHOAN/VIETQR, chốt DA_TT, trừ kho, cộng điểm & đẩy pha chế"]
    Save --> MsgOk["Đồng bộ màn hình phụ khách hàng & In hóa đơn nhiệt K80"]
    MsgOk --> EndOk(["Kết thúc - Hoàn tất"])

    style Save fill:#d4edda,stroke:#28a745,color:#155724
    style MsgOk fill:#d4edda,stroke:#28a745,color:#155724
    style Err1 fill:#f8d7da,stroke:#dc3545,color:#721c24
    style Err2 fill:#f8d7da,stroke:#dc3545,color:#721c24
```

## UC21 — Quản lý đánh giá & phản hồi món
- **Tác nhân:** Khách hàng, Quản lý | **Số luồng:** `1 Positive (Xanh)` + `2 Negative (Đỏ)`
- **Bảng SQL:** `reviews, bills, drinks` | **Ánh xạ Test Case:** Auto: TC49 | Manual: M-UC21-01, M-UC21-02
- **Ảnh sơ đồ PNG:** [`UC21_Workflow.png`](Workflows_25UC/UC21_Workflow.png)

```mermaid
flowchart TD
    Start(["Bắt đầu: Khách vào Đơn đã đặt hoặc Quản lý mở /Review (/Review/Index)"])
    Start --> Cond1{"Đơn hàng của khách đã thanh toán / giao hoàn tất (DA_TT / DA_GIAO)?"}
    Cond1 -- Sai / Negative 1 --> Err1["Không hiển thị quyền gửi đánh giá đối với đơn chưa thanh toán/chưa giao (1a)"]
    Err1 --> End1(["Kết thúc - Chưa đủ điều kiện"])
    Cond1 -- Đúng --> Step1["Khách chọn số sao & nhập nhận xét (hoặc QL phản hồi / ẩn-hiện tại /Review)"]
    Step1 --> Cond2{"Đã chọn mức đánh giá hợp lệ trong vùng 1–5 sao?"}
    Cond2 -- Sai / Negative 2 --> Err2["Hệ thống nhắc khách chọn số sao từ 1 đến 5 hợp lệ trước khi gửi (2a)"]
    Err2 --> End2(["Kết thúc - Thiếu số sao"])
    Cond2 -- Đúng / Positive --> Save["Lưu đánh giá (is_approved=1) hoặc reply_comment / Ẩn-Hiện vào bảng reviews"]
    Save --> MsgOk["Cập nhật điểm sao TB trên Thực đơn & phản hồi hiển thị ngay"]
    MsgOk --> EndOk(["Kết thúc - Hoàn tất"])

    style Save fill:#d4edda,stroke:#28a745,color:#155724
    style MsgOk fill:#d4edda,stroke:#28a745,color:#155724
    style Err1 fill:#f8d7da,stroke:#dc3545,color:#721c24
    style Err2 fill:#f8d7da,stroke:#dc3545,color:#721c24
```

## UC22 — Quản lý giao hàng & Phân công Shipper
- **Tác nhân:** Nhân viên (Thu ngân / Giao hàng), Khách hàng, Quản lý | **Số luồng:** `1 Positive (Xanh)` + `2 Negative (Đỏ)`
- **Bảng SQL:** `bills, users, shift_assignments` | **Ánh xạ Test Case:** Auto: TC50 | Manual: M-UC22-01, M-UC22-02
- **Ảnh sơ đồ PNG:** [`UC22_Workflow.png`](Workflows_25UC/UC22_Workflow.png)

```mermaid
flowchart TD
    Start(["Bắt đầu: Vào Giao hàng (/Delivery) xử lý đơn order_type = 'GIAO_HANG'"])
    Start --> Cond1{"Nhân viên đang trong ca làm ([RequireActiveShift]) hoặc Quản lý?"}
    Cond1 -- Sai / Negative 1 --> Err1["Khóa quyền & tự chuyển nhân viên ngoài ca về /Attendance (1a)"]
    Err1 --> End1(["Kết thúc - Ngoài ca trực"])
    Cond1 -- Đúng --> Step1["Xem đơn 'Đang chuẩn bị' (tính ship GPS) → chọn Shipper GiaoHang trong ca"]
    Step1 --> Cond2{"Có nhân viên GiaoHang đang trong ca khả dụng để phân công?"}
    Cond2 -- Sai / Negative 2 --> Err2["Cảnh báo không có Shipper điểm danh để Quản lý điều phối trực tiếp (2a)"]
    Err2 --> End2(["Kết thúc - Chưa phân công được"])
    Cond2 -- Đúng / Positive --> Save["Gán shipper_id, DANG_GIAO → Shipper chốt thu tiền DA_GIAO (/Delivery/MyDeliveries)"]
    Save --> MsgOk["Cập nhật delivered_at, cộng điểm & hiển thị Shipper lên /MyOrders"]
    MsgOk --> EndOk(["Kết thúc - Hoàn tất"])

    style Save fill:#d4edda,stroke:#28a745,color:#155724
    style MsgOk fill:#d4edda,stroke:#28a745,color:#155724
    style Err1 fill:#f8d7da,stroke:#dc3545,color:#721c24
    style Err2 fill:#f8d7da,stroke:#dc3545,color:#721c24
```

## UC23 — Quản lý nhà cung cấp & công nợ
- **Tác nhân:** Quản lý | **Số luồng:** `1 Positive (Xanh)` + `2 Negative (Đỏ)`
- **Bảng SQL:** `suppliers, stock_transactions` | **Ánh xạ Test Case:** Auto: TC51 | Manual: M-UC23-01, M-UC23-02
- **Ảnh sơ đồ PNG:** [`UC23_Workflow.png`](Workflows_25UC/UC23_Workflow.png)

```mermaid
flowchart TD
    Start(["Bắt đầu: Quản lý mở Nhà cung cấp & Công nợ (/Supplier)"])
    Start --> Step1["Thêm/Sửa/Ngừng hợp tác NCC hoặc thực hiện Thanh toán công nợ"]
    Step1 --> Cond1{"Tên & SĐT nhà cung cấp không bỏ trống và không trùng SĐT?"}
    Cond1 -- Sai / Negative 1 --> Err1["Báo lỗi trùng SĐT hoặc thiếu Tên/SĐT, yêu cầu kiểm tra lại (3a)"]
    Err1 --> End1(["Kết thúc - Không lưu NCC"])
    Cond1 -- Đúng --> Cond2{"Nếu Trả nợ: số tiền thanh toán lớn hơn 0 và ≤ dư nợ hiện tại (current_debt)?"}
    Cond2 -- Sai / Negative 2 --> Err2["Cảnh báo không được thanh toán vượt số nợ, giữ current_debt ≥ 0 (4a)"]
    Err2 --> End2(["Kết thúc - Từ chối trả quá nợ"])
    Cond2 -- Đúng / Positive --> Save["Cập nhật suppliers & trừ giảm current_debt nguyên tử trong SQL"]
    Save --> MsgOk["Đồng bộ tức thì đối tác Đang hợp tác sang dropdown nhập kho UC16"]
    MsgOk --> EndOk(["Kết thúc - Hoàn tất"])

    style Save fill:#d4edda,stroke:#28a745,color:#155724
    style MsgOk fill:#d4edda,stroke:#28a745,color:#155724
    style Err1 fill:#f8d7da,stroke:#dc3545,color:#721c24
    style Err2 fill:#f8d7da,stroke:#dc3545,color:#721c24
```

## UC24 — Quản lý bảo trì máy móc & thiết bị
- **Tác nhân:** Quản lý, Nhân viên | **Số luồng:** `1 Positive (Xanh)` + `3 Negative (Đỏ)`
- **Bảng SQL:** `equipments, maintenance_logs, maintenance_providers, operating_expenses` | **Ánh xạ Test Case:** Auto: TC52 | Manual: M-UC24-01, M-UC24-02
- **Ảnh sơ đồ PNG:** [`UC24_Workflow.png`](Workflows_25UC/UC24_Workflow.png)

```mermaid
flowchart TD
    Start(["Bắt đầu: Mở Quản lý Bảo trì Thiết bị (/Equipment)"])
    Start --> Cond1{"Quản lý hoặc Nhân viên đang trong ca làm ([RequireActiveShift])?"}
    Cond1 -- Sai / Negative 1 --> Err1["Nhân viên ngoài ca bị chặn & điều hướng về /Attendance (3a)"]
    Err1 --> End1(["Kết thúc - Ngoài ca trực"])
    Cond1 -- Đúng --> Step1["ScanAndNotifyDueMaintenance(); Thêm/Sửa máy hoặc Ghi bảo trì (Đơn vị, Chi phí)"]
    Step1 --> Cond2{"Mã thiết bị (code) không trùng & chu kỳ bảo dưỡng lớn hơn 0?"}
    Cond2 -- Sai / Negative 2 --> Err2["Báo lỗi trùng mã thiết bị hoặc chu kỳ ≤ 0, từ chối lưu (2a)"]
    Err2 --> End2(["Kết thúc - Sai thông số máy"])
    Cond2 -- Đúng --> Cond3{"Chi phí bảo trì nhập vào ≥ 0?"}
    Cond3 -- Sai / Negative 3 --> Err3["Báo lỗi nhập chi phí bảo trì nhỏ hơn 0 và chặn ghi DB (5a)"]
    Err3 --> End3(["Kết thúc - Từ chối chi phí âm"])
    Cond3 -- Đúng / Positive --> Save["Lưu equipments, maintenance_logs & chi phí lớn hơn 0 tự ghi operating_expenses ('BAO_TRI')"]
    Save --> MsgOk["Giữ cảnh báo đỏ nếu đang sửa; đồng bộ chi phí sang Báo cáo UC15"]
    MsgOk --> EndOk(["Kết thúc - Hoàn tất"])

    style Save fill:#d4edda,stroke:#28a745,color:#155724
    style MsgOk fill:#d4edda,stroke:#28a745,color:#155724
    style Err1 fill:#f8d7da,stroke:#dc3545,color:#721c24
    style Err2 fill:#f8d7da,stroke:#dc3545,color:#721c24
    style Err3 fill:#f8d7da,stroke:#dc3545,color:#721c24
```

## UC25 — ChatBot CSKH & Tư vấn Google Gemini
- **Tác nhân:** Khách hàng, Khách vãng lai | **Số luồng:** `1 Positive (Xanh)` + `3 Negative (Đỏ)`
- **Bảng SQL:** `drinks, categories, promotions, flash_sales, bills` | **Ánh xạ Test Case:** Auto: TC12–TC17, TC28, TC53 | Manual: M-UC25-01
- **Ảnh sơ đồ PNG:** [`UC25_Workflow.png`](Workflows_25UC/UC25_Workflow.png)

```mermaid
flowchart TD
    Start(["Bắt đầu: Bấm bong bóng Hỗ trợ & Tư vấn (_ChatBotWidget.cshtml)"])
    Start --> Step1["Chọn chip gợi ý nhanh hoặc gửi câu hỏi (tư vấn món, giờ mở, tra HD.../SĐT)"]
    Step1 --> Cond1{"Tần suất hợp lệ (≤ 30 lượt hỏi / phút / IP)?"}
    Cond1 -- Sai / Negative 1 --> Err1["ChatBotController trả HTTP 429 nhắc khách đợi một lát"]
    Err1 --> End1(["Kết thúc - Giới hạn tần suất"])
    Cond1 -- Đúng --> Cond2{"Câu hỏi thuộc phạm vi quán cafe / thực đơn / đơn hàng?"}
    Cond2 -- Sai / Negative 2 --> Err2["Bộ lọc từ chối lịch sự (onTopic=false), trả 0 thẻ món & hướng dẫn hỏi về quán"]
    Err2 --> End2(["Kết thúc - Chặn câu ngoài lề"])
    Cond2 -- Đúng --> Cond3{"Google Gemini (3.5-flash-lite) phản hồi bình thường (không 429/503)?"}
    Cond3 -- Sai / Negative 3 --> Err3["Tự chuyển model dự phòng (2.5-flash-lite/2.5-flash) hoặc bộ phân tích SQL nội bộ"]
    Err3 --> End3(["Kết thúc - Trả lời từ Fallback"])
    Cond3 -- Đúng / Positive --> Save["Truy vấn SQL thực tế (drinks, bills) kết hợp Gemini tổng hợp câu trả lời"]
    Save --> MsgOk["Hiển thị thẻ món thật ('Thêm vào giỏ' / 'Chi tiết') & nút điều hướng nhanh"]
    MsgOk --> EndOk(["Kết thúc - Hoàn tất"])

    style Save fill:#d4edda,stroke:#28a745,color:#155724
    style MsgOk fill:#d4edda,stroke:#28a745,color:#155724
    style Err1 fill:#f8d7da,stroke:#dc3545,color:#721c24
    style Err2 fill:#f8d7da,stroke:#dc3545,color:#721c24
    style Err3 fill:#f8d7da,stroke:#dc3545,color:#721c24
```

