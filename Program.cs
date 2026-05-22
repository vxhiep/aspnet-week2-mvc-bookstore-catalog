using BookStoreWeek2.Mvc.Services;

var builder = WebApplication.CreateBuilder(args);

// Đăng ký dịch vụ BookService dạng Singleton lưu trữ dữ liệu tập trung suốt vòng đời app
builder.Services.AddSingleton<BookService>();

// Đăng ký các dịch vụ MVC Core Engine vào hệ thống
builder.Services.AddControllersWithViews();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

//app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();
app.UseAuthorization();

// Định tuyến URL mặc định của hệ thống MVC
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();