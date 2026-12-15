// ===== Thêm vào Program.cs của web, TRƯỚC dòng "var app = builder.Build();" =====
using CafePoly.Assistant;

builder.Services.Configure<AssistantOptions>(builder.Configuration.GetSection("Assistant"));
builder.Services.AddMemoryCache();
builder.Services.AddHttpClient<IGoiYService, GoiYService>();

// Dùng đúng tên chuỗi kết nối của web (thường là "DefaultConnection").
// Nếu web đang dùng System.Data.SqlClient thì đổi Microsoft.Data.SqlClient thành System.Data.SqlClient.
builder.Services.AddScoped<IAssistantData>(sp =>
{
    var cs = sp.GetRequiredService<IConfiguration>().GetConnectionString("DefaultConnection")!;
    return new SqlAssistantData(() => new Microsoft.Data.SqlClient.SqlConnection(cs));
});
