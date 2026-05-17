using ECommerce.Domain.Contract;
using ECommerce.Persistence.Data.DbContexts;

using ECommerce.Persistence.IdentityData.DbContexts;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace Ecommerce.API.ExsitantionMethods
{
    public static class WebApplicationRegister
    {
        public static async Task<WebApplication> MaigrationDatabaseAsync(this WebApplication app)
        {

          await  using var scope = app.Services.CreateAsyncScope();


            var dbContex = scope.ServiceProvider.GetRequiredService<StoreDbContext>();

            var pendingMigration = await dbContex.Database.GetPendingMigrationsAsync();
            if (pendingMigration.Any())
            {
                dbContex.Database.Migrate();
            }

            return app;
        }

        public static async Task<WebApplication> MaigrationIdentityDatabaseAsync(this WebApplication app)
        {

            await using var scope = app.Services.CreateAsyncScope();


            var dbContex = scope.ServiceProvider.GetRequiredService<StoreIdentityDbContext>();

            var pendingMigration = await dbContex.Database.GetPendingMigrationsAsync();
            if (pendingMigration.Any())
            {
                dbContex.Database.Migrate();
            }

            return app;
        }
        public static async Task<WebApplication> SeedDataAsync (this WebApplication app)
        {
           using var scope = app.Services.CreateScope();
            var dataIntializer = scope.ServiceProvider.GetRequiredKeyedService<IDataIntializer>("Defualt");

           await dataIntializer.DataSeedingAsync();

            return app;
        }

        public static async Task<WebApplication> SeedIdentityDataAsync(this WebApplication app)
        {
            using var scope = app.Services.CreateScope();

            var dataIntializer = scope.ServiceProvider.GetRequiredKeyedService<IDataIntializer>("Identity");

            await dataIntializer.DataSeedingAsync();

            return app;
        }

    }
}
