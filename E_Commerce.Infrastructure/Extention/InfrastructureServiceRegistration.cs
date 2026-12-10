using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using E_Commerce.Application.Contracts;
using E_Commerce.Application.Services.InterFace;
using E_Commerce.Domain.Contracts;
using E_Commerce.Infrastructure.Data.Contexts;
using E_Commerce.Infrastructure.Data.Identity.Data;
using E_Commerce.Infrastructure.Data.Identity.Entitys;
using E_Commerce.Infrastructure.Data.Identity.Services;
using E_Commerce.Infrastructure.Repostores;
using E_Commerce.Infrastructure.SeedData;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using StackExchange.Redis;
using Microsoft.IdentityModel.Tokens;
using E_Commerce.Infrastructure.Payment;

namespace E_Commerce.Infrastructure.Extention
{
    public static class InfrastructureServiceRegistration
    {
        public static IServiceCollection AddInfrastructureService(this IServiceCollection services, IConfiguration configurations)
        {
            services.AddDbContext<StorDbContext>(options => options.UseSqlServer(configurations.GetConnectionString("DefualtConnection")));
            
            services.AddKeyedScoped<IDataSeeder , CatalogDataSeeder>("Catalog");
            services.AddKeyedScoped<IDataSeeder, IdentityDataSeader>("Identity");

            services.AddScoped<IUnitOfWork, UnitOfWork>();

            services.AddSingleton<IConnectionMultiplexer>(conf =>
            { 
                return ConnectionMultiplexer.Connect(configurations.GetConnectionString("RedisConnection")!);
            });

            services.AddScoped<IBasketRepository, BasketRepository>();
            services.AddSingleton<ICachRepository, CachRepository>();

            //Connection Identity String
            services.AddDbContext<StoreIdentityDbContext>(options => options.UseSqlServer(configurations.GetConnectionString("IdentityConnection")));

            services.AddIdentityCore<ApplicationUser>()
                .AddRoles<IdentityRole>()
                .AddEntityFrameworkStores<StoreIdentityDbContext>();

            services.AddScoped<IIdentityService, IdentityService>();
            services.AddSingleton<ICachRepository, CachRepository>();



            services.AddScoped<ITokenService, TokenService>();
            var jwtSettings = configurations.GetSection("JWT").Get<TokenSettings>() ?? throw new InvalidOperationException("JWT settings are not configured properly.");

            services.AddAuthentication(opt =>
            {
                opt.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                opt.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            }).AddJwtBearer(opt=>
            {
                opt.SaveToken = true;

                opt.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidIssuer = jwtSettings.Issuer,
                    ValidateAudience = true,
                    ValidAudience = jwtSettings.Audience,
                    ValidateLifetime = true,
                    RequireExpirationTime = true,
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings.SecretKey)),
                    ClockSkew = TimeSpan.Zero

                };

            });

            services.AddScoped<IPaymentGetWay, StripePaymentGetWay>();
            return services;


        }
    }
}
