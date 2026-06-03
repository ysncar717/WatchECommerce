using Business.Profiles;
using Business.Services;
using Core.Abstracts;
using Core.Abstracts.IServices;
using Core.Concretes.Entities;
using Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Business
{
    /// <summary>
    /// IOC (Inversion of Control / Dependency Injection) konfigürasyonu için yardımcı sınıf.
    /// Uygulamanın başlangıcında tüm servisleri (DbContext, Identity, AutoMapper, Business Services vb.) 
    /// dependency injection konteynerine kaydetmek için kullanılır.
    /// 
    /// Bu sınıf extension method içerdiği için Startup.cs veya Program.cs'te şu şekilde çağrılır:
    /// builder.Services.AddCustomServices(configuration);
    /// </summary>
    public static class IOC
    {
        
        public static IServiceCollection AddCustomServices(this IServiceCollection services, IConfiguration configuration)
        {
            
            services.AddDbContext<ShopContext>(opt => opt.UseSqlite(configuration.GetConnectionString("shop_db")));


           
            services.AddIdentity<ApplicationUser, IdentityRole>()
                    .AddEntityFrameworkStores<ShopContext>()
                    .AddDefaultTokenProviders();


           
            services.AddAutoMapper(cfg =>
            {
                cfg.AddProfile<ShowroomProfiles>();
                cfg.AddProfile<LoginProfiles>();
                cfg.AddProfile<ShopProfiles>();
                cfg.AddProfile<OrderProfiles>();
            });


            services.AddScoped<IUnitOfWork, UnitOfWork>();

           
            services.AddScoped<IShowroomService, ShowroomService>();
            services.AddScoped<ILoginService, LoginService>();
            services.AddScoped<IShopService, ShopService>();
            services.AddScoped<IOrderService, OrderService>();

           
            return services;
        }
    }
}
