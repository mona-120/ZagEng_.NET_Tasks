using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ShopEasy.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace ShopEasy.Data.Configurations
{
    public class CustomerProfileConfiguration : IEntityTypeConfiguration<CustomerProfile>
    {
        public void Configure(EntityTypeBuilder<CustomerProfile> builder) 
        {
            builder.ToTable("CustomerProfiles", "shop");
            builder.Property(c => c.Address).HasMaxLength(300);
            builder.Property(c => c.City).HasMaxLength(100);
            builder.Property(c => c.PostalCode).HasMaxLength(20);
            builder.Property(c => c.NationalId).HasMaxLength(30).HasColumnType("nchar(14)");

            builder.HasOne(cp => cp.Customer)
                   .WithOne(c => c.Profile)
                   .HasForeignKey<CustomerProfile>(cp => cp.CustomerId)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
