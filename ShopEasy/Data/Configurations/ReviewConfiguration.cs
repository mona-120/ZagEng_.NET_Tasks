using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ShopEasy.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace ShopEasy.Data.Configurations
{
    public class ReviewConfiguration : IEntityTypeConfiguration<Review>
    {
        public void Configure(EntityTypeBuilder<Review> builder)
        {
            builder.ToTable("Reviews", "shop");
            builder.Property(r => r.Rating).IsRequired();
            builder.Property(r => r.Comment).IsRequired(false).HasMaxLength(1000);
            builder.Property(r => r.CreatedAt).HasDefaultValueSql("GETUTCDATE()");
            builder.HasIndex(r => new { r.ProductId, r.CustomerId }).HasDatabaseName("IX_Reviews_Product_Customer");
            builder.HasOne(p => p.Product)
                .WithMany(r => r.Reviews)
                .OnDelete(DeleteBehavior.Cascade);
            builder.HasOne(c => c.Customer)
                .WithMany(r => r.Reviews)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
