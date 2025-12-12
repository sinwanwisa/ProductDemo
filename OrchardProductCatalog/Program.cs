using OrchardCore.Logging;

var builder = WebApplication.CreateBuilder(args);

builder.Host.UseNLogHost();

builder.Services.AddOrchardCms();
builder.Services.AddControllersWithViews();

var app = builder.Build();

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.MapControllerRoute(
    name: "product",
    pattern: "{controller=Product}/{action=Index}/{id?}"
);

app.UseOrchardCore();  // <- OrchardCore หลังจาก MVC

app.Run();
