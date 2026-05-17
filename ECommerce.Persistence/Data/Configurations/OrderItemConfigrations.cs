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
    public class OrderItemConfigration : IEntityTypeConfiguration<OrderItems>
    {
        public void Configure(EntityTypeBuilder<OrderItems> builder)
        {
            builder.Property(x => x.Price).HasColumnType("decimal(8,2)");

            builder.OwnsOne(x => x.Product,

                y =>
                {
                    y.Property(x => x.ProductName).HasMaxLength(100);
                    y.Property(x => x.PictureUrl).HasMaxLength(200);
                   

                });
        }
    }
}
