using FoodDelivery.Domain.Entities;
using FoodDelivery.Domain.ValueObjects;
using FoodDelivery.Infrastructure.EntityFramework.Converters;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FoodDelivery.Infrastructure.EntityFramework.Configurations
{
    public class UserConfiguration : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            builder.ToTable("Users");
            builder.HasKey(u => u.Id);

            // Простые поля
            builder.Property(u => u.Name).IsRequired().HasMaxLength(100);
            builder.Property(u => u.Email).IsRequired().HasMaxLength(255);

            // PhoneNumber — с конвертером
            builder.Property(u => u.PhoneNumber)
                   .HasConversion(new PhoneNumberConverter())
                   .HasColumnName("PhoneNumber")
                   .IsRequired()
                   .HasMaxLength(20);

            // Address — через OwnsOne
            builder.OwnsOne(u => u.Address, a =>
            {
                a.Property(ad => ad.Street).HasColumnName("Street").IsRequired().HasMaxLength(200);
                a.Property(ad => ad.City).HasColumnName("City").IsRequired().HasMaxLength(100);
                a.Property(ad => ad.PostalCode).HasColumnName("PostalCode").IsRequired().HasMaxLength(20);
                a.Property(ad => ad.Apartment).HasColumnName("Apartment").HasMaxLength(50);
                a.Property(ad => ad.Notes).HasColumnName("Notes").HasMaxLength(255);
            });
        }
    }
}