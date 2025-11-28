using E.Commerce.Domain.Contracts;
using E.Commerce.Persistence.Data.DataSeed;
using E.Commerce.Persistence.Data.DbContexts;
using E.Commerce.Persistence.Repositories;
using E.Commerce.Services;
using E.Commerce.Services.Abstraction;
using E.Commerce.Services.MappingProfiles;
using E.Commerce.WebApi.CustomMiddlewares;
using E.Commerce.WebApi.Extensions;
using E.Commerce.WebApi.Factories;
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
            // Create the WebApplication builder
            var builder = WebApplication.CreateBuilder(args);
            #endregion

            #region Register Services
            // Add MVC Controllers
            builder.Services.AddControllers();

            // Swagger / OpenAPI setup
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            // Configure SQL Server DbContext
            builder.Services.AddDbContext<StoreDbContext>(options =>
            {
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
            });

            // Register Data Initialization & UnitOfWork
            builder.Services.AddScoped<IDataInitializer, DataInitializer>();
            builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

            // AutoMapper registration
            builder.Services.AddAutoMapper(typeof(ServiceAssemblyReference).Assembly);

            // Product services
            builder.Services.AddScoped<IProductService, ProductService>();
            builder.Services.AddTransient<ProductPictureUrlResolver>();

            // Redis connection
            builder.Services.AddSingleton<IConnectionMultiplexer>(sp =>
                ConnectionMultiplexer.Connect(builder.Configuration.GetConnectionString("RedisConnection")!)
            );

            // Basket repository and service
            builder.Services.AddScoped<IBasketRepository, BasketRepository>();
            builder.Services.AddScoped<IBasketService, BasketService>();

            // Cahce repository and service
            builder.Services.AddScoped<ICahceRepository, CahceRepository>();
            builder.Services.AddScoped<ICacheService, CacheService>();

            // Handle Valdiations 
            builder.Services.Configure<ApiBehaviorOptions>(options =>
            {
                options.InvalidModelStateResponseFactory = ApiResponseFactory.GenerateApiValidationResponse;
            });
           
            #endregion

            #region Build Application
            // Build application
            var app = builder.Build();

            // Apply migrations and seed database
            await app.MigrateDatabaseAsync();
            await app.SeedDatabaseAsync();
            #endregion

            #region Configure Pipeline
            // Enable Swagger only in Development environment

            // Custom Middleware for Exception Handling
            #region Bd Logic For Exception handler
            /*
            app.Use(async (context, Next) =>
                {
                    try
                    {
                        await Next.Invoke();
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine(ex.Message);
                        context.Response.StatusCode = StatusCodes.Status500InternalServerError;
                        await context.Response.WriteAsJsonAsync(new
                        {
                            StatusCode = StatusCodes.Status500InternalServerError,
                            Error = $"An UnExpected Error Occured : {ex.Message}"
                        });
                    }
                }); 
            */
            #endregion

            app.UseMiddleware<ExceptionHandlerMiddleware>();


            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            // Enforce HTTPS
            app.UseHttpsRedirection();

            // Authorization middleware
            app.UseAuthorization();

            // Enable static files (images, etc.)
            app.UseStaticFiles();

            // Map controller endpoints
            app.MapControllers();
            #endregion

            #region Run Application
            // Run the application
            await app.RunAsync();
            #endregion
        }
    }
}
