using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using FoodDelivery.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FoodDelivery.Infrastructure.EntityFramework.Configurations
{
    public class OrderItemConfiguration : IEntityTypeConfiguration<OrderItem>
    {
        public void Configure(EntityTypeBuilder<OrderItem> builder)
        {
            builder.ToTable("OrderItems");
            builder.HasKey(oi => oi.Id);

            builder.Property(oi => oi.OrderId).IsRequired();
            builder.Property(oi => oi.MenuItemId).IsRequired();
            builder.Property(oi => oi.Name).IsRequired().HasMaxLength(100);
            builder.Property(oi => oi.Price).IsRequired().HasColumnType("decimal(18,2)");
            builder.Property(oi => oi.Quantity).IsRequired();
        }
    }
}