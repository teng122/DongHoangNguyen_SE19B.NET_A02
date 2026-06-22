using FUNewsManagement.DataAccess.Models;
using FUNewsManagement.Repository.Interfaces;
using FUNewsManagement.Repository.Repositories;
using FUNewsManagement.Service.Interfaces;
using FUNewsManagement.Service.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// 1. Thêm cấu hình Razor Pages
builder.Services.AddRazorPages();

// 2. Cấu hình kết nối DB Context lấy từ appsettings.json
builder.Services.AddDbContext<FUNewsManagementContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DbContext")));

// 3. Cấu hình Session 
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// 4. Đăng ký các tầng DAOs (Data Access Objects)
builder.Services.AddScoped<FUNewsManagement.DataAccess.DAO.CategoryDAO>();
builder.Services.AddScoped<FUNewsManagement.DataAccess.DAO.SystemAccountDAO>();
builder.Services.AddScoped<FUNewsManagement.DataAccess.DAO.NewsArticleDAO>();

// 5. Đăng ký các tầng Repositories
builder.Services.AddScoped<ISystemAccountRepository, SystemAccountRepository>();
builder.Services.AddScoped<INewsArticleRepository, NewsArticleRepository>();
builder.Services.AddScoped<ICategoryRepository, CategoryRepository>();
builder.Services.AddScoped<ITagRepository, TagRepository>();

// 6. Đăng ký các tầng Services
builder.Services.AddScoped<ISystemAccountService, SystemAccountService>();
builder.Services.AddScoped<INewsArticleService, NewsArticleService>();
builder.Services.AddScoped<ICategoryService, CategoryService>();
builder.Services.AddScoped<ITagService, TagService>();

// 7. Kích hoạt SignalR
builder.Services.AddSignalR();

// 🔥 CHỈ GỌI BUILD ĐÚNG 1 LẦN DUY NHẤT Ở ĐÂY
var app = builder.Build();

// Cấu hình Middleware hệ thống
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

// Kích hoạt Session & Quyền
app.UseSession();
app.UseAuthorization();

// Định tuyến trang mặc định chuyển hướng sang /News
app.MapGet("/", context =>
{
    context.Response.Redirect("/News");
    return Task.CompletedTask;
});

app.MapRazorPages();

app.MapHub<DongHoangNguyenRazorPages.Hubs.NewsHub>("/newsHub");

app.Run();