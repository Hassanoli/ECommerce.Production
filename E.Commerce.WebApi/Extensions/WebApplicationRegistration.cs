using E.Commerce.Domain.Contracts;
using E.Commerce.Persistence.Data.DbContexts;
using Microsoft.EntityFrameworkCore;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;

namespace E.Commerce.WebApi.Extensions
{
    public static class WebApplicationRegistration
    {
        #region Migrate Database
        public static async Task<WebApplication> MigrateDatabaseAsync(this WebApplication app)
        {
           await using var scope = app.Services.CreateAsyncScope();
            var DbContextService = scope.ServiceProvider.GetRequiredService<StoreDbContext>();
            var PendingMigrations = await DbContextService.Database.GetPendingMigrationsAsync();
            if (PendingMigrations.Any())
               await DbContextService.Database.MigrateAsync();
            return app;
        }
        #endregion

        #region Seed Database
        public static async Task<WebApplication> SeedDatabaseAsync(this WebApplication app)
        {
            await using var scope = app.Services.CreateAsyncScope();
            var DataInitializerService = scope.ServiceProvider.GetRequiredService<IDataInitializer>();
          await  DataInitializerService.InitializeAsync();

            return app;
        }
        #endregion
    }
}
