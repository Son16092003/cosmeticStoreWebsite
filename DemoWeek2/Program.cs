using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using DemoWeek2.Data;
using DemoWeek2.AppData;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DemoWeek2Connection")
    ?? throw new InvalidOperationException("Connection string 'DemoWeek2Connection' not found.");

builder.Services.AddDbContext<AppDBContext>(options =>
    options.UseSqlServer(connectionString));

// Cấu hình Identity
builder.Services.AddDefaultIdentity<AppUser>(options =>
    options.SignIn.RequireConfirmedAccount = false)
    .AddEntityFrameworkStores<AppDBContext>();

// Đăng ký dịch vụ Session và cache
builder.Services.AddDistributedMemoryCache(); // Cache trong bộ nhớ
builder.Services.AddSession(cfg =>
{
    cfg.Cookie.Name = "xuanthulab";              // Tên Cookie lưu session
    cfg.IdleTimeout = TimeSpan.FromMinutes(30);  // Timeout 30 phút
    cfg.Cookie.HttpOnly = true;                  // Chống truy cập JS
    cfg.Cookie.IsEssential = true;               // Bắt buộc để hoạt động
});

// Add services to the container.
builder.Services.AddControllersWithViews();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseSession(); // ⚠️ Phải gọi sau UseRouting, trước UseEndpoints

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();



app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.MapRazorPages();

app.Run();
