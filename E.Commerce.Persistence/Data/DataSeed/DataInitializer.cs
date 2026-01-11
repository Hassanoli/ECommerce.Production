using E.Commerce.Domain.Contracts;
using E.Commerce.Domain.Entities;
using E.Commerce.Domain.Entities.OrderModule;
using E.Commerce.Domain.Entities.ProductModule;
using E.Commerce.Persistence.Data.DbContexts;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace E.Commerce.Persistence.Data.DataSeed
{
    public class DataInitializer : IDataInitializer
    {
        #region Fields
        private readonly StoreDbContext _dbContext;
        #endregion

        #region Constructor
        public DataInitializer(StoreDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        #endregion

        #region Initialize Method
        public async Task InitializeAsync()
        {
            Console.WriteLine("Seeding Brands...");

            try
            {
                var HasProducts = await _dbContext.Products.AnyAsync();
                var HasBrands = await _dbContext.ProductBrands.AnyAsync();
                var HasTypes = await _dbContext.ProductTypes.AnyAsync();
                var HasDeliveryMethods = await _dbContext.Set<DeliveryMethod>().AnyAsync();

                if (HasBrands && HasProducts && HasTypes && HasDeliveryMethods) return;

                if (!HasBrands)
                {
                    await SeedDataFromJsonAsync<ProductBrand, int>("brands.json", _dbContext.ProductBrands);
                    Console.WriteLine("Seeding Brands...");

                }

                if (!HasTypes)
                {
                    await SeedDataFromJsonAsync<ProductType, int>("types.json", _dbContext.ProductTypes);
                    Console.WriteLine("Seeding Types...");

                }

                if (!HasProducts)
                {
                    await SeedDataFromJsonAsync<Product, int>("products.json", _dbContext.Products);
                    Console.WriteLine("Seeding Products...");

                }

                if (!HasDeliveryMethods)
                {
                    await SeedDataFromJsonAsync<DeliveryMethod, int>("delivery.json", _dbContext.Set<DeliveryMethod>());
                    Console.WriteLine("Seeding Delivery Methods...");
                }

                await _dbContext.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Data Seed Is Failed {ex}");
            }
        }
        #endregion

        #region Seed From JSON
        //private void SeedDataFromJson<T, TKey>(string FileName, DbSet<T> dbSet) where T : BaseEntity<TKey>
        //{
        //    var FilePath = @"..\..\..\E.Commerce.Persistence\Data\DataSeed\JSONFiles\" + FileName;



        //    if (!File.Exists(FilePath))
        //        throw new FileNotFoundException($"File{FileName} Is Not Found");

        //    try
        //    {
        //        using var dataStreams = File.OpenRead(FilePath);

        //        var data = JsonSerializer.Deserialize<List<T>>(dataStreams, new JsonSerializerOptions
        //        {
        //            PropertyNameCaseInsensitive = true
        //        });

        //        if (data is not null)
        //        {
        //            dbSet.AddRange(data);
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        Console.WriteLine($"Error While Reading JSON File : {ex}");
        //        return;
        //    }
        //}

        private async Task SeedDataFromJsonAsync<T, TKey>(string FileName, DbSet<T> dbSet) where T : BaseEntity<TKey>
        {
            var root = Directory.GetCurrentDirectory();
            var filePath = Path.Combine(root, @"..\E.Commerce.Persistence\Data\DataSeed\JSONFiles\", FileName);
            filePath = Path.GetFullPath(filePath);

            if (!File.Exists(filePath))
                throw new FileNotFoundException($"File {FileName} Is Not Found. FullPath: {filePath}");

            try
            {
                using var dataStreams = File.OpenRead(filePath);

                var data = await JsonSerializer.DeserializeAsync<List<T>>(dataStreams, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                if (data is not null)
                {
                    await dbSet.AddRangeAsync(data);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error While Reading JSON File : {ex}");
                return;
            }
        }

        #endregion
    }
}
