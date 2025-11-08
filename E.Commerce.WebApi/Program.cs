using E.Commerce.Domain.Contracts;
using E.Commerce.Persistence.Data.DataSeed;
using E.Commerce.Persistence.Data.DbContexts;
using E.Commerce.WebApi.Extensions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace E.Commerce.WebApi
{
    public class Program
    {
        public static void Main(string[] args)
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
            #endregion

            #region Build App
            var app = builder.Build();

            #region DataSeed - Apply Migration
            app.MigrateDatabase()
               .SeedDatabase();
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

            app.MapControllers();
            #endregion

            #region Run App
            app.Run();
            #endregion
        }
    }
}
