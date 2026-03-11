using Microsoft.EntityFrameworkCore;
using TapChiKhoaHoc.Models;
using TapChiKhoaHoc.Services;
using TapChiKhoaHoc.ViewModels;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.Extensions.FileProviders;
using TapChiKhoaHoc.Helpers;
var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<QlTapchiContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("TapChiDb")));

builder.Services.Configure<EmailSettings>(
    builder.Configuration.GetSection("EmailSettings"));

builder.Services.AddTransient<EmailService>();


var cloudinarySettings = builder.Configuration.GetSection("CloudinarySettings")
    .Get<TapChiKhoaHoc.ViewModels.CloudinarySettings>();

if (cloudinarySettings == null)
{
    throw new Exception("Lỗi cấu hình: CloudinarySettings không được tìm thấy. Vui lòng kiểm tra appsettings.json.");
}

builder.Services.AddSingleton(cloudinarySettings);

builder.Services.AddScoped<CloudinaryService>();


builder.Services.AddScoped<KiemTraTrangThaiTaiKhoan>();
builder.Services.AddControllersWithViews();

    builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
        .AddCookie(options =>
        {
            options.LoginPath = "/TaiKhoan/DangNhap"; 
            options.AccessDeniedPath = "/Home/AccessDenied"; 
            options.ExpireTimeSpan = TimeSpan.FromDays(30); 
            options.SlidingExpiration = true;
            options.EventsType = typeof(KiemTraTrangThaiTaiKhoan);
        });

    builder.Services.AddSession(options =>
    {
        options.IdleTimeout = TimeSpan.FromMinutes(10); 
        options.Cookie.HttpOnly = true;
        options.Cookie.IsEssential = true;
    });
builder.Services.AddSignalR();
builder.Services.AddHostedService<KiemTraHanPhanBienService>();
var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
string pathAnhBia = @"D:\TapChiKhoaHoc\AnhBiaSoTapChi"; 
if (Directory.Exists(pathAnhBia))
{
    app.UseStaticFiles(new StaticFileOptions
    {
        FileProvider = new PhysicalFileProvider(pathAnhBia),
        RequestPath = "/anhbia" 
    });
}
app.UseRouting();

app.UseSession();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");
app.MapHub<TapChiKhoaHoc.Hubs.ThongBaoHub>("/thongbaoHub");
app.Run();
