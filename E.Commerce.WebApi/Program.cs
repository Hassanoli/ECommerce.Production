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
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using StackExchange.Redis;
using System.Threading.Tasks;

namespace E.Commerce.WebApi
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            #region Builder Initialization
            var builder = WebApplication.CreateBuilder(args);
            #endregion

            #region Register Services

            #region MVC & Swagger
            builder.Services.AddControllers();
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();
            #endregion

            #region Store DbContext
            builder.Services.AddDbContext<StoreDbContext>(options =>
            {
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
            });
            #endregion

            #region Data Initializers & UnitOfWork
            builder.Services.AddKeyedScoped<IDataInitializer, DataInitializer>("Default");
            builder.Services.AddKeyedScoped<IDataInitializer, IdentityDataInitializer>("Identity");
            builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
            #endregion

            #region AutoMapper
            builder.Services.AddAutoMapper(typeof(ServiceAssemblyReference).Assembly);
            #endregion

            #region Product Services
            builder.Services.AddScoped<IProductService, ProductService>();
            builder.Services.AddTransient<ProductPictureUrlResolver>();
            #endregion

            #region Redis
            builder.Services.AddSingleton<IConnectionMultiplexer>(sp =>
                ConnectionMultiplexer.Connect(builder.Configuration.GetConnectionString("RedisConnection")!)
            );
            #endregion

            #region Basket Services
            builder.Services.AddScoped<IBasketRepository, BasketRepository>();
            builder.Services.AddScoped<IBasketService, BasketService>();
            #endregion

            #region Cache Services
            builder.Services.AddScoped<ICahceRepository, CahceRepository>();
            builder.Services.AddScoped<ICacheService, CacheService>();
            #endregion

            #region Validation Response Factory
            builder.Services.Configure<ApiBehaviorOptions>(options =>
            {
                options.InvalidModelStateResponseFactory = ApiResponseFactory.GenerateApiValidationResponse;
            });
            #endregion

            #region Identity DbContext
            builder.Services.AddDbContext<StoreIdentityDbContext>(options =>
            {
                options.UseSqlServer(builder.Configuration.GetConnectionString("IdentityConnection"));
            });
            builder.Services.AddScoped<IAuthenticationService , AuthenticationService>(); 
            #endregion

            #region Identity Core
            builder.Services.AddIdentityCore<ApplicationUser>()
                .AddRoles<IdentityRole>()
                .AddEntityFrameworkStores<StoreIdentityDbContext>();
            #endregion

            #endregion

            #region Build Application
            var app = builder.Build();

            #region Apply Migrations & Seed Data
            await app.MigrateDatabaseAsync();
            await app.MigrateIdentityDatabaseAsync();
            await app.SeedDatabaseAsync();
            await app.SeedIdentityDatabaseAsync();
            #endregion

            #endregion

            #region Configure Pipeline

            #region Exception Handling Middleware
            app.UseMiddleware<ExceptionHandlerMiddleware>();
            #endregion

            #region Swagger Config
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }
            #endregion

            app.UseHttpsRedirection();
            app.UseAuthorization();
            app.UseStaticFiles();
            app.MapControllers();

            #endregion

            #region Run Application
            await app.RunAsync();
            #endregion
        }
    }
}
