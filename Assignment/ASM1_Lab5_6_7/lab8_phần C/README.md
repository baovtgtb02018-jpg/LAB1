# Phần C (Lab 8) — Quy trình Git (Nhánh, Conventional Commits & Pull Request)

## 1. Quy ước đặt tên nhánh & Commit (Conventional Commits)
- **Nguyên tắc nhánh `main`:** Luôn ở trạng thái build và `dotnet test` xanh; không commit code hỏng trực tiếp lên `main`.
- **Tên nhánh tính năng theo công việc:**
  - `feature/...` hoặc `test/...` (ví dụ: `feature/assignment`, `feature/lab8-phan-c`, `test/gio-hang`).
  - Các nhánh `feature/**` tự động kích hoạt workflow `.github/workflows/tests.yml` trên GitHub Actions khi push, và Pull Request vào `main` cũng kích hoạt CI kiểm tra tự động trước khi merge.
- **Chuẩn commit (Conventional Commits):**
  - `feat:` thêm tính năng / khung kiểm thử mới
  - `test:` bổ sung / chỉnh sửa ca kiểm thử
  - `fix:` sửa lỗi test hoặc framework
  - `docs:` cập nhật tài liệu, báo cáo, `README.md`
  - `refactor:` tái cấu trúc code (không đổi hành vi)

---

## 2. Quy trình chuẩn khi thêm tính năng / ca kiểm thử
1. Đồng bộ code mới nhất từ `main` trước khi tách nhánh để tránh xung đột:
   ```bash
   git checkout main
   git pull origin main
   ```
2. Tạo nhánh tính năng nhỏ gọn theo đầu việc:
   ```bash
   git checkout -b feature/lab8-phan-c
   ```
3. Kiểm tra `dotnet build` và `dotnet test` đạt **0 Error**, toàn bộ ca test **Passed**, sau đó commit:
   ```bash
   git add .
   git commit -m "docs: bo sung quy trinh Git va thu muc lab8_phan C"
   ```
4. Đẩy nhánh lên GitHub:
   ```bash
   git push -u origin feature/lab8-phan-c
   ```
5. Mở **Pull Request** (`feature/lab8-phan-c` → `main`) trên GitHub:
   - Kiểm tra phần **Files changed** (so sánh thay đổi gọn, rõ ràng).
   - Chờ workflow **Selenium .NET CI** báo xanh (`All checks have passed`).
   - Chụp ảnh trang Pull Request (hiện phần so sánh thay đổi và nút **Merge pull request**), sau đó bấm **Merge pull request** để gộp vào `main`.

---

## 3. Quy trình xử lý xung đột (Merge Conflict)
1. Khi gặp conflict lúc `git pull` hoặc tạo Pull Request:
   - Mở file bị xung đột, kiểm tra kỹ phần cần giữ (`HEAD` và nhánh đích).
   - **Xóa sạch** các dấu mốc conflict (`<<<<<<<`, `=======`, `>>>>>>>`).
2. Chạy lại toàn bộ `dotnet build` và `dotnet test` để chắc chắn không làm hỏng code.
3. Commit kết quả giải quyết conflict và push lại lên nhánh.

---

## 4. Lịch sử nhánh & Pull Request thực tế trên repo `LAB1`
| Hạng mục | Tên nhánh / PR | Mô tả |
|---|---|---|
| PR lịch sử #5 | `feature/assignment` → `main` | Merge pull request #5 (`912fa9f`) |
| Nhánh thử conflict | `feature/conflict-test` | Kiểm thử và xử lý xung đột merge |
| Nhánh Lab 8 Phần C | `feature/lab8-phan-c` → `main` | Thêm `lab8_phần C/`, cập nhật exclude `.csproj` và `README.md` |
