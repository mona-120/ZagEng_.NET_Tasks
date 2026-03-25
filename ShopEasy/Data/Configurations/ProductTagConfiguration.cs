using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ShopEasy.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace ShopEasy.Data.Configurations
{
    public class ProductTagConfiguration : IEntityTypeConfiguration<ProductTag>
    {
        public void Configure(EntityTypeBuilder<ProductTag> builder)
        {
            builder.ToTable("ProductTags", "shop");
            builder.HasKey(pt => new { pt.ProductId, pt.TagId });

            builder.HasOne(p => p.Product)
                   .WithMany(pt => pt.productTags)
                   .HasForeignKey(pt => pt.ProductId);

            builder.HasOne(t => t.Tag)
                   .WithMany(pt => pt.productTags)
                   .HasForeignKey(pt => pt.TagId);


        }
    }
}
