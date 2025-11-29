using E.Commerce.Domain.Contracts;
using E.Commerce.Persistence.Data.DbContexts;
using E.Commerce.Persistence.IdentityData.DbContext;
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
        public static async Task<WebApplication> MigrateIdentityDatabaseAsync(this WebApplication app)
        {
           await using var scope = app.Services.CreateAsyncScope();
            var DbContextService = scope.ServiceProvider.GetRequiredService<StoreIdentityDbContext>();
            var PendingMigrations = await DbContextService.Database.GetPendingMigrationsAsync();
            if (PendingMigrations.Any())
               await DbContextService.Database.MigrateAsync();
            return app;
        }
        #endregion

        #region Seed Database
        public static async Task<WebApplication> SeedDatabaseAsync(this WebApplication app)
        {
            await using var Scope = app.Services.CreateAsyncScope();
            var dbContextService = Scope.ServiceProvider.GetRequiredService<StoreDbContext>();
            var DataInitilaizerService = Scope.ServiceProvider.GetRequiredKeyedService<IDataInitializer>("Default");
            await DataInitilaizerService.InitializeAsync();
            return app;
        }
        public static async Task<WebApplication> SeedIdentityDatabaseAsync(this WebApplication app)
        {
            await using var Scope = app.Services.CreateAsyncScope();
            var dbContextService = Scope.ServiceProvider.GetRequiredService<StoreDbContext>();
            var DataInitilaizerService = Scope.ServiceProvider.GetRequiredKeyedService<IDataInitializer>("Identity");
            await DataInitilaizerService.InitializeAsync();
            return app;
        }
        #endregion
    }
}
