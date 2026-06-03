using Business;
using Business.Services;
using Core.Abstracts;
using Core.Abstracts.IServices;
using Data;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped<IShopService, ShopService>();

builder.Services.AddScoped<IPaymentService, PaymentService>();
builder.Services.AddScoped<IOrderService, OrderService>();

builder.Services.AddCustomServices(builder.Configuration);

builder.Services.ConfigureApplicationCookie(options =>
{
    // Giriş yapılmadığında yönlendirilecek doğru adres (çoğul 'Accounts')
    options.LoginPath = "/Accounts/Login";
    options.LogoutPath = "/Accounts/Logout";

    // Opsiyonel: Yetkisiz bir sayfaya erişilmek istendiğinde
    options.AccessDeniedPath = "/Accounts/Login";
});

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var context = services.GetRequiredService<ShopContext>(); 
    Data.DbInitializer.Seed(context);
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
