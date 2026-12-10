using E_Commerce.Application.Profiles;
using E_Commerce.Application.Services.Classes;
using E_Commerce.Application.Services.InterFace;
using Microsoft.Extensions.DependencyInjection;

namespace E_Commerce.API.Extention
{
    public static class ApplicationServiceRegistration
    {
        public static IServiceCollection AddApplicationService(this IServiceCollection services)
        {
            // 2. غير typeof(ApplicationServiceRegistration) إلى typeof(ProductProfile)
            var assembly = typeof(ProductProfile).Assembly;

            // 3. أضف (c => { }, assembly) زي ما كانت مكتوبة عندك بالضبط في الأول
            services.AddAutoMapper(c => { }, assembly);

            services.AddScoped<IProductService, ProductService>();
            services.AddScoped<IBasketService, BasketService>();
            services.AddScoped<IAuthenticationService, AuthenticationService>();
            services.AddScoped<ICachService,CachService>();
            services.AddScoped<IOrderService, OrderService>();
            services.AddScoped<IPaymentsService, PaymentsService>();

            return services;
        }
    }
}