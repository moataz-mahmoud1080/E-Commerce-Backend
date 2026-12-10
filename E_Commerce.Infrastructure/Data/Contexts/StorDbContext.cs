using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using E_Commerce.Domain.Entities.Order;
using E_Commerce.Domain.Entities.Product;
using Microsoft.EntityFrameworkCore;

namespace E_Commerce.Infrastructure.Data.Contexts
{
    public class StorDbContext(DbContextOptions<StorDbContext> options) : DbContext(options)
    {
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(StorDbContext).Assembly);
        }


        public DbSet<Product> products { get; set; }
        public DbSet<ProductBrand> productBrands { get; set; }
        public DbSet<ProductType> productTypes { get; set; }
        public DbSet<Order>  Orders { get; set; }
        public DbSet<DeliveryMethod> DeliveryMethods { get; set; }

    }
}
