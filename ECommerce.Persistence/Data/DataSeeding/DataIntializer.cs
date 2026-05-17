using ECommerce.Domain.Contract;
using Microsoft.EntityFrameworkCore;
using ECommerce.Persistence.Data.DbContexts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ECommerce.Domain.Entities;
using System.Text.Json;
using ECommerce.Domain.Entities.ProductModule;
using ECommerce.Domain.Entities.OrderModule;

namespace ECommerce.Persistence.Data.DataSeeding
{
    public class DataIntializer : IDataIntializer
    {
        private readonly StoreDbContext _dbContext;

        public DataIntializer(StoreDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public  async Task DataSeedingAsync()
        {
            try
            {
                var hasProduct =await _dbContext.Products.AnyAsync();

                var hasBrand =await _dbContext.ProductBrands.AnyAsync();

                var hasType =await _dbContext.ProductTypes.AnyAsync();

                var hasDelivery = await _dbContext.Set<DeliveryMethod>().AnyAsync();

                if (hasProduct && hasBrand && hasType && hasDelivery)
                    return;

                if (!hasBrand)
                {
                  await  SeedingDataFromJson<ProductBrand, int>("brands.json",_dbContext.ProductBrands);
                }

                if (!hasType)
                {
                  await  SeedingDataFromJson<ProductType,int>("types.json",_dbContext.ProductTypes);
                }

               await _dbContext.SaveChangesAsync();

                if (!hasProduct)
                {
                   await SeedingDataFromJson<Product,int>("products.json",_dbContext.Products);
                    
                }

                if (!hasDelivery)
                {
                    await SeedingDataFromJson<DeliveryMethod, int>("delivery.json", _dbContext.Set<DeliveryMethod>());
                }


                await _dbContext.SaveChangesAsync();
            }
            catch (Exception ex)
            {

                Console.WriteLine($"Error during Intializtion {ex}");
            }
        }


        private async Task SeedingDataFromJson<T, TKey>(string fileName, DbSet<T> dbsed) where T : BaseEntity<TKey>
        {
            //H:\route2\.net\visual\APIProject\Ecommerce\ECommerce.Persistence\Data\JsonFiles\brands.json

            //  var filePath = @"..\ECommerce.Persistence\Data\JsonFiles"+fileName;

            var filePath = Path.Combine("..", "ECommerce.Persistence", "Data", "JsonFiles", fileName);

            if (!File.Exists(filePath))
                throw new FileNotFoundException("Json not found Path",filePath);

            try
            {
                var dataStrem = File.OpenRead(filePath);

                var data = await JsonSerializer.DeserializeAsync<List<T>>(dataStrem , new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true,
                });

                if (data is not null)
                {
                   await dbsed.AddRangeAsync(data);
                }
            }
            catch (Exception ex)
            {

                Console.WriteLine($"Error While Reading Data from Json {ex}");

            }
        }

    }
}
