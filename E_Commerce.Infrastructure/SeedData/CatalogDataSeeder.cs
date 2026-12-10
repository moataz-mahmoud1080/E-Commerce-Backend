using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using E_Commerce.Domain.Contracts;
using E_Commerce.Domain.Entities.Order;
using E_Commerce.Domain.Entities.Product;
using E_Commerce.Infrastructure.Data.Contexts;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace E_Commerce.Infrastructure.SeedData
{
    public class CatalogDataSeeder(StorDbContext dbContext , ILogger<CatalogDataSeeder> logger) : IDataSeeder
    {
        public async Task SeedAsync(CancellationToken ct = default)
        {
            var pindingMigration = await dbContext.Database.GetPendingMigrationsAsync(ct);
            if (pindingMigration.Any())
                await dbContext.Database.MigrateAsync(ct);

            // Seedding Files (Brands, Types, Products) -- > Default PAth Of Project
            // Path BaseDirectory + DataSeed
            // C:\D\RouteWork\06 Cycle 45\09 ASP.NET Core Web APIs\Session 01\DemosDemo Group 02\E_Commerce\E_Commerce.API\E_Commerce.API.csproj / DataSeed

            var seedRout = Path.Combine(AppContext.BaseDirectory, "DataSeed");

            await SeedIfEmptyAsync<Product>(seedRout, "products.json", ct);
            await SeedIfEmptyAsync<ProductBrand>(seedRout, "brands.json", ct);
            await SeedIfEmptyAsync<ProductType>(seedRout, "types.json", ct);
            await SeedIfEmptyAsync<DeliveryMethod>(seedRout, "delivery.json", ct);

            var result =await dbContext.SaveChangesAsync(ct);

            if (result > 0)
                logger.LogInformation($"{result} Rows Added");
            else
                logger.LogInformation($"DataBase Alreade Seeded");



        }

        private async Task SeedIfEmptyAsync<T>(string root , string fileName ,CancellationToken ct = default) where T : class
        {
            if(await dbContext.Set<T>().AnyAsync(ct)) return;

            var filePath = Path.Combine(root , fileName);
            if (!File.Exists(filePath))
            {
                logger.LogError($"File {filePath} does not exist");
                return;
            }
            using var fileStream= File.OpenRead(filePath);

            var option = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true 
            };
            

            var items = await JsonSerializer.DeserializeAsync<List<T>>(fileStream,option ,ct);
            if(items?.Any()??false)
                dbContext.Set<T>().AddRange(items);

        }
    }
}
