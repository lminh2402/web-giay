using khoaLuan_webGiay.Data;
using khoaLuan_webGiay.Hubs;
using khoaLuan_webGiay.Service;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.FileProviders;
using DinkToPdf;
using DinkToPdf.Contracts;


var builder = WebApplication.CreateBuilder(args);

// Khởi tạo các dịch vụ cần thiết cho ứng dụng
// Session được dùng để lưu trữ dữ liệu tạm thời trên server (ví dụ: Giỏ hàng nếu không lưu DB, hoặc trạng thái đăng nhập)
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession();

// Thư viện hỗ trợ xuất file PDF (có thể dùng cho hóa đơn)
builder.Services.AddSingleton(typeof(IConverter), new SynchronizedConverter(new PdfTools()));

// Cấu hình hỗ trợ mô hình MVC (Có Controller và có View)
builder.Services.AddControllersWithViews();

// Thêm dịch vụ SignalR dùng để làm chức năng Chat thời gian thực (Real-time)
builder.Services.AddSignalR();

// Đăng ký kết nối Database (Entity Framework Core)
builder.Services.AddDbContext<KhoaLuanContext>(options => {
    // Chuỗi kết nối được lấy từ file appsettings.json
    options.UseSqlServer(builder.Configuration.GetConnectionString("ShoseShop"));
});

// Đăng ký cấu hình gửi Email
builder.Services.Configure<SmtpSettings>(builder.Configuration.GetSection("SmtpSettings"));
// Đăng ký Dependency Injection (DI) cho các Interface và Class tương ứng
// Scoped nghĩa là mỗi request (HTTP Request) sẽ tạo ra 1 instance (phiên bản) mới
builder.Services.AddScoped<IEmailService, EmailService>();
builder.Services.AddScoped<IChatbotService, DbChatbotService>();


// Cấu hình cơ chế Xác thực (Authentication) bằng Cookie
// Khi người dùng đăng nhập, thông tin sẽ được lưu vào Cookie của trình duyệt
builder.Services.AddAuthentication(options =>
{
    options.DefaultScheme = "MyCookieAuth";
})
.AddCookie("MyCookieAuth", options =>
{
    options.LoginPath = "/Users/Login"; // Đường dẫn chuyển hướng khi chưa đăng nhập mà muốn vào trang bảo mật
    options.AccessDeniedPath = "/Users/AccessDenied"; // Đường dẫn khi người dùng không đủ quyền (VD: User vào trang Admin)
    options.ExpireTimeSpan = TimeSpan.FromMinutes(30); // Thời gian sống của Cookie (30 phút)

    options.Cookie.HttpOnly = true; // Chống tấn công XSS (Javascript không thể lấy được Cookie)
    options.Cookie.SecurePolicy = CookieSecurePolicy.Always; // Yêu cầu sử dụng HTTPS
    options.Cookie.SameSite = SameSiteMode.None; // Cho phép gửi cookie chéo site (dùng cho API hoặc Frontend riêng biệt)
});



builder.Services.Configure<FormOptions>(options =>
{
    options.MultipartBodyLengthLimit = 104857600; // 100MB
});



// Cấu hình CORS (Cross-Origin Resource Sharing)
// Cho phép ứng dụng nhận Request từ các tên miền (domain) khác biệt (thường dùng khi React/Vue/Angular gọi API tới ASP.NET)
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowClient", policy =>
    {
        policy.WithOrigins("https://localhost:5001") // Cho phép URL này kết nối tới
              .AllowAnyHeader() // Cho phép tất cả các Header
              .AllowAnyMethod() // Cho phép GET, POST, PUT, DELETE...
              .AllowCredentials(); // ⚠️ Cực kỳ quan trọng để Frontend có thể gửi Cookie (Session) lên Server
    });
});

builder.Services.AddSingleton<IUserIdProvider, CustomUserIdProvider>();



var app = builder.Build();

app.Use(async (context, next) =>
{
    if (context.Request.Path.Value != null &&
        (context.Request.Path.Value.Contains("aspnetcore-browser-refresh.js") ||
         context.Request.Path.Value.Contains("browser-refresh")))
    {
        context.Response.StatusCode = 404;
        return;
    }

    await next();
});

app.UseWebSockets();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new PhysicalFileProvider(
        Path.Combine(Directory.GetCurrentDirectory(), "wwwroot")),
    RequestPath = ""
});

app.UseCookiePolicy(new CookiePolicyOptions
{
    MinimumSameSitePolicy = SameSiteMode.None
});


// Bật middleware quản lý Cookie
app.UseCookiePolicy();

// Cấu hình cơ chế Định tuyến (Routing)
app.UseRouting();

// Khởi động Session (Phải đặt TRƯỚC UseAuthentication/UseAuthorization)
app.UseSession();

// Kích hoạt Xác thực (Đăng nhập chưa?)
app.UseAuthentication();
// Kích hoạt Phân quyền (Có quyền truy cập trang này không?)
app.UseAuthorization();

// Áp dụng CORS đã cấu hình ở trên
app.UseCors("AllowClient");

// Cấu hình đường dẫn (Endpoint) cho tính năng Chat (SignalR)
app.MapHub<ChatHub>("/chathub");

// Cấu hình Định tuyến mặc định của MVC
// Cú pháp: {Controller}/{Hàm trong Controller}/{Tham số truyền vào}
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}"); // Mặc định truy cập vào trang Home/Index

// Bắt đầu chạy ứng dụng (Chờ đón request từ người dùng)
app.Run();
