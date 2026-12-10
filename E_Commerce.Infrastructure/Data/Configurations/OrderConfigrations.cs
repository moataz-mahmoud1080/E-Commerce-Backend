using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using E_Commerce.Domain.Entities.Order;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace E_Commerce.Infrastructure.Data.Configurations
{
    internal class OrderConfigrations : IEntityTypeConfiguration<Order>
    {
        public void Configure(EntityTypeBuilder<Order> builder)
        {
            builder.HasMany(o => o.Items)
                .WithOne()
                .OnDelete(DeleteBehavior.Cascade);

            builder.Property(o=>o.Subtotal).HasColumnType("decimal(8,2)");

            builder.OwnsOne(o => o.ShipToAddress, address =>
            {
                address.Property(o => o.FirstName).HasMaxLength(50);
                address.Property(o => o.LastName).HasMaxLength(50);
                address.Property(o => o.City).HasMaxLength(50);
                address.Property(o => o.Counrty).HasMaxLength(50);
                address.Property(o => o.Street).HasMaxLength(50);
            });

            builder.Property(o => o.Status).HasConversion<string>().HasMaxLength(50);


        }
    }
}
