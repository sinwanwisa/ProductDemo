using OrchardCore.Logging;

var builder = WebApplication.CreateBuilder(args);

// Logging (ถ้าใช้)
builder.Host.UseNLogHost();

// ⭐ สำคัญที่สุด
builder.Services.AddOrchardCms();

var app = builder.Build();

// ไม่จำเป็น แต่ใส่ได้
app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

// ⭐ Orchard middleware
app.UseOrchardCore();

app.Run();
