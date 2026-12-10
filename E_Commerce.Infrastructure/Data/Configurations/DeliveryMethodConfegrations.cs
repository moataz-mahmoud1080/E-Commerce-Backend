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
    internal class DeliveryMethodConfegrations : IEntityTypeConfiguration<DeliveryMethod>
    {
        public void Configure(EntityTypeBuilder<DeliveryMethod> builder)
        {
            builder.Property(d => d.Cost).HasColumnType("decimal(8, 2)");
            builder.Property(d => d.DeliveryTime).HasColumnType("VarChar").HasMaxLength(50);
            builder.Property(d => d.Description).HasColumnType("VarChar").HasMaxLength(100);
            builder.Property(d => d.ShortName).HasColumnType("VarChar").HasMaxLength(50);
        }
    }
}
