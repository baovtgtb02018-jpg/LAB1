# HƯỚNG DẪN HOÀN THIỆN PHẦN A (LAB 5)

## 1. Cài đặt các gói NuGet bắt buộc
Mở Package Manager Console hoặc terminal tại thư mục project chạy:
```bash
dotnet add package Microsoft.Extensions.Configuration.Json
dotnet add package Microsoft.Extensions.Configuration.Binder
```
> **Lưu ý theo đề bài**: Nếu thiếu `Microsoft.Extensions.Configuration.Binder`, hàm `.Get<TestConfig>()` sẽ bị gạch đỏ báo lỗi biên dịch.

---

## 2. Khai báo CopyToOutputDirectory trong file `.csproj`
Mở file `.csproj` của dự án của bạn (click đúp vào project trong Visual Studio hoặc mở bằng VS Code), thêm khối `<ItemGroup>` sau vào bên trong thẻ `<Project>`:

```xml
  <ItemGroup>
    <None Update="Config\appsettings.json">
      <CopyToOutputDirectory>PreserveNewest</CopyToOutputDirectory>
    </None>
  </ItemGroup>
```
*(Nếu bạn để file ở `Config/appsettings.json`, dòng trên đảm bảo khi build `dotnet build` hoặc chạy `dotnet test`, file json sẽ tự động copy vào `bin/Debug/netX.X/Config/appsettings.json`, tránh lỗi `FileNotFoundException`).*

---

## 3. Cách xóa bỏ URL viết cứng (Hardcoded URL) trong các file `.cs`
Theo tiêu chí chấm: **KHÔNG còn URL viết cứng trong bất kỳ file .cs nào**.

Thay vì viết:
```csharp
driver.Navigate().GoToUrl("https://www.saucedemo.com");
```
Hãy đổi thành:
```csharp
using Lab5.Config; // Hoặc namespace của bạn

driver.Navigate().GoToUrl(ConfigReader.Config.BaseUrl);
```
Tương tự, các giá trị timeout cũng dùng:
```csharp
TimeSpan.FromSeconds(ConfigReader.Config.TimeoutSeconds);
```
