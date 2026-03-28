using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.Cookies;
using NBTBooks.Models;

var builder = WebApplication.CreateBuilder(args);

// 1. Đăng ký Database Context (Kết nối SQL Server)
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// 2. Đăng ký dịch vụ Đăng nhập (Authentication) - Cực kỳ quan trọng để sửa lỗi của bạn
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";      // Trang chuyển đến nếu chưa đăng nhập
        options.LogoutPath = "/Account/Logout";    // Đường dẫn đăng xuất
        options.AccessDeniedPath = "/Account/AccessDenied"; // Trang cấm nếu không đủ quyền (User vào trang Admin)
        options.ExpireTimeSpan = TimeSpan.FromHours(1); // Cookie tồn tại trong 1 tiếng
    });

// 3. Đăng ký các dịch vụ MVC
builder.Services.AddControllersWithViews();

// 4. Cấu hình Session (Dùng cho Giỏ hàng)
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

var app = builder.Build();

// --- Cấu hình Pipeline (Thứ tự các dòng cực kỳ quan trọng) ---

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

// THỨ TỰ THẦN THÁNH: Session -> Authentication -> Authorization
app.UseSession();        // 1. Cho phép dùng giỏ hàng
app.UseAuthentication(); // 2. Xác định "Ông là ai?" (Sửa lỗi bạn gặp phải)
app.UseAuthorization();  // 3. Xác định "Ông được làm gì?"

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();