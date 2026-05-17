using ECommerce.Domain.Entities.OrderModule;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Persistence.Data.Configurations
{
    public class OrderConfigrations : IEntityTypeConfiguration<Order>
    {
        public void Configure(EntityTypeBuilder<Order> builder)
        {
            builder.Property(x => x.SubTotal).HasColumnType("decimal(8,2)");

            builder.OwnsOne(x => x.Address,
                y =>
                {
                    y.Property(x => x.FirstName).HasMaxLength(50);
                    y.Property(x => x.LastName).HasMaxLength(50);
                    y.Property(x => x.City).HasMaxLength(50);
                    y.Property(x => x.Street).HasMaxLength(50);
                    y.Property(x => x.Country).HasMaxLength(50);
                }

                );
        }
    }
}
