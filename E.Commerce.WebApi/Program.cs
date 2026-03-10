using E.Commerce.Domain.Contracts;
using E.Commerce.Domain.Entities.IdentityModule;
using E.Commerce.Persistence.Data.DataSeed;
using E.Commerce.Persistence.Data.DbContexts;
using E.Commerce.Persistence.IdentityData.DataSeed;
using E.Commerce.Persistence.IdentityData.DbContext;
using E.Commerce.Persistence.Repositories;
using E.Commerce.Services;
using E.Commerce.Services.Abstraction;
using E.Commerce.Services.MappingProfiles;
using E.Commerce.WebApi.CustomMiddlewares;
using E.Commerce.WebApi.Extensions;
using E.Commerce.WebApi.Factories;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using StackExchange.Redis;
using System.Text;

namespace E.Commerce.WebApi
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            #region Builder
            var builder = WebApplication.CreateBuilder(args);
            #endregion

            #region Controllers & Swagger
            builder.Services.AddControllers();
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();
            #endregion

            #region Store DbContext
            builder.Services.AddDbContext<StoreDbContext>(options =>
            {
                options.UseSqlServer(
                    builder.Configuration.GetConnectionString("DefaultConnection"));
            });
            #endregion

            #region Identity DbContext
            builder.Services.AddDbContext<StoreIdentityDbContext>(options =>
            {
                options.UseSqlServer(
                    builder.Configuration.GetConnectionString("IdentityConnection"));
            });
            #endregion

            #region Identity Core
            builder.Services.AddIdentityCore<ApplicationUser>(options =>
            {
                options.User.RequireUniqueEmail = true;
            })
            .AddRoles<IdentityRole>()
            .AddEntityFrameworkStores<StoreIdentityDbContext>();
            #endregion

            #region JWT Authentication (? ONE TIME ONLY)
            builder.Services
                .AddAuthentication(options =>
                {
                    options.DefaultAuthenticateScheme =
                        JwtBearerDefaults.AuthenticationScheme;
                    options.DefaultChallengeScheme =
                        JwtBearerDefaults.AuthenticationScheme;
                })
                .AddJwtBearer(options =>
                {
                    options.SaveToken = true;
                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuer = true,
                        ValidateAudience = true,
                        ValidateLifetime = true,
                        ValidateIssuerSigningKey = true,

                        ValidIssuer =
                            builder.Configuration["JWTOptions:Issuer"],
                        ValidAudience =
                            builder.Configuration["JWTOptions:Audience"],

                        IssuerSigningKey =
                            new SymmetricSecurityKey(
                                Encoding.UTF8.GetBytes(
                                    builder.Configuration["JWTOptions:SecuirtyKey"]!
                                )
                            )
                    };
                });
            #endregion

            #region Unit Of Work & Data Seed
            builder.Services.AddKeyedScoped<IDataInitializer, DataInitializer>("Default");
            builder.Services.AddKeyedScoped<IDataInitializer, IdentityDataInitializer>("Identity");
            builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
            #endregion

            #region AutoMapper
            builder.Services.AddAutoMapper(typeof(ServiceAssemblyReference).Assembly);
            #endregion

            #region Application Services
            builder.Services.AddScoped<IProductService, ProductService>();
            builder.Services.AddScoped<IOrderService, OrderService>();
            builder.Services.AddScoped<IAuthenticationService, AuthenticationService>();
            builder.Services.AddTransient<ProductPictureUrlResolver>();
            #endregion

            #region Redis
            builder.Services.AddSingleton<IConnectionMultiplexer>(_ =>
                ConnectionMultiplexer.Connect(
                    builder.Configuration.GetConnectionString("RedisConnection")!
                ));
            #endregion

            #region Basket & Cache
            builder.Services.AddScoped<IBasketRepository, BasketRepository>();
            builder.Services.AddScoped<IBasketService, BasketService>();

            builder.Services.AddScoped<ICahceRepository, CahceRepository>();
            builder.Services.AddScoped<ICacheService, CacheService>();
            builder.Services.AddScoped<IPaymentServices, PaymentServices>();
            #endregion

            #region Validation Factory
            builder.Services.Configure<ApiBehaviorOptions>(options =>
            {
                options.InvalidModelStateResponseFactory =
                    ApiResponseFactory.GenerateApiValidationResponse;
            });
            #endregion

            #region Build App
            var app = builder.Build();
            #endregion

            #region Migrations & Seeding
            await app.MigrateDatabaseAsync();
            await app.MigrateIdentityDatabaseAsync();
            await app.SeedDatabaseAsync();
            await app.SeedIdentityDatabaseAsync();
            #endregion

            #region Middleware Pipeline
            app.UseMiddleware<ExceptionHandlerMiddleware>();

            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();
            app.UseAuthentication();
            app.UseAuthorization();

            app.MapControllers();
            #endregion

            #region Run
            await app.RunAsync();
            #endregion
        }
    }
}
