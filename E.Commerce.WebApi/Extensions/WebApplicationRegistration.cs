using E.Commerce.Domain.Contracts;
using E.Commerce.Persistence.Data.DbContexts;
using Microsoft.EntityFrameworkCore;
using System.Runtime.CompilerServices;

namespace E.Commerce.WebApi.Extensions
{
    public static class WebApplicationRegistration
    {
        #region Migrate Database
        public static WebApplication MigrateDatabase(this WebApplication app)
        {
            using var scope = app.Services.CreateScope();
            var DbContextService = scope.ServiceProvider.GetRequiredService<StoreDbContext>();

            if (DbContextService.Database.GetPendingMigrations().Any())
                DbContextService.Database.Migrate();

            return app;
        }
        #endregion

        #region Seed Database
        public static WebApplication SeedDatabase(this WebApplication app)
        {
            using var scope = app.Services.CreateScope();
            var DataInitializerService = scope.ServiceProvider.GetRequiredService<IDataInitializer>();

            DataInitializerService.Initialize();

            return app;
        }
        #endregion
    }
}
