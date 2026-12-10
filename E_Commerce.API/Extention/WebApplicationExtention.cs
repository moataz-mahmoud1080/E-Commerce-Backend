using E_Commerce.Domain.Contracts;

namespace E_Commerce.API.Extention
{
    public static class WebApplicationExtention
    {
        public static async Task<WebApplication> SeedDataAsync(this WebApplication webApplication)
        {
            using var scope= webApplication.Services.CreateScope();
            var seeder = scope.ServiceProvider.GetRequiredKeyedService<IDataSeeder>("Catalog");
            var Identityseeder = scope.ServiceProvider.GetRequiredKeyedService<IDataSeeder>("Identity");

            await seeder.SeedAsync();
            await Identityseeder.SeedAsync();
            return webApplication;
        }
    }
}
