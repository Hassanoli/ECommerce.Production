using E.Commerce.Domain.Contracts;
using E.Commerce.Persistence.Data.DataSeed;
using E.Commerce.Persistence.Data.DbContexts;
using E.Commerce.Persistence.Repositories;
using E.Commerce.Services;
using E.Commerce.Services.Abstraction;
using E.Commerce.Services.MappingProfiles;
using E.Commerce.WebApi.Extensions;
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
            #region Create Builder
            var builder = WebApplication.CreateBuilder(args);
            #endregion

            #region Add Services to Container
            // Add services to the container.
            builder.Services.AddControllers();

            // Swagger / OpenAPI
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            // DbContext Configuration
            builder.Services.AddDbContext<StoreDbContext>(options =>
            {
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
            });

            // Data Seeding
            builder.Services.AddScoped<IDataInitializer, DataInitializer>();
            builder.Services.AddScoped<IUnitOfWork , UnitOfWork>();
            //builder.Services.AddAutoMapper(X=> X.AddProfile<ProductProfile>());
            //builder.Services.AddAutoMapper(X => X.LicenseKey = "", typeof(ProductProfile).Assembly);
            builder.Services.AddAutoMapper(typeof(ServiceAssemblyReference).Assembly);
            builder.Services.AddScoped<IProductService,ProductService>();
            builder.Services.AddTransient<ProductPictureUrlResolver>();
            builder.Services.AddSingleton<IConnectionMultiplexer>(Sp =>
            {
                return ConnectionMultiplexer.Connect(builder.Configuration.GetConnectionString("RedisConnection")!);
            });

            builder.Services.AddScoped<IBasketRepository, BasketRepository>();
            builder.Services.AddScoped<IBasketService, BasketService>();

            #endregion

            #region Build App
            var app = builder.Build();

            #region DataSeed - Apply Migration
           await app.MigrateDatabaseAsync();
           await app.SeedDatabaseAsync();
            #endregion
            #endregion

            #region Configure HTTP Request Pipeline
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();

            app.UseStaticFiles();

            app.MapControllers();
            #endregion

            #region Run App
            await app.RunAsync();
            #endregion
        }
    }
}
