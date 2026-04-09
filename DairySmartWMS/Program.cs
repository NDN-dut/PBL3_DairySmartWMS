using DairySmartWMS.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// --- THÊM ĐOẠN NÀY VÀO ---
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
// -------------------------

// Đăng ký Service
builder.Services.AddScoped<DairySmartWMS.Services.IProductService, DairySmartWMS.Services.ProductService>();
builder.Services.AddScoped< DairySmartWMS.Services.IInboundService, DairySmartWMS.Services.InBoundService>();
var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

// --- ĐOẠN CODE KÍCH HOẠT SEED DATA ---
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var context = services.GetRequiredService<DairySmartWMS.Data.ApplicationDbContext>();
        // Gọi hàm tự động nạp dữ liệu
        DairySmartWMS.Data.DbInitializer.Initialize(context);
    }
    catch (Exception ex)
    {
        // Ghi log nếu có lỗi (chỉ dùng lúc code)
        Console.WriteLine("Lỗi khi nạp dữ liệu mẫu: " + ex.Message);
    }
}
// --------------------------------------

app.Run();
