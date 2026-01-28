using Domain.Aggregates.ProductAggregates;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EFCore.Configurations.ProductConfigurations
{
    public class ProductConfiguration : IEntityTypeConfiguration<Product>
    {
        public void Configure(EntityTypeBuilder<Product> builder)
        {
            builder.ToTable(nameof(Product));

            builder.HasKey(p => p.Id);

            builder.Property(p => p.Title)
                   .IsRequired()
                   .HasMaxLength(200);

            builder.Property(p => p.Description)
                   .HasMaxLength(1000);

            builder.Property(p => p.UnitPrice)
                   .IsRequired()
                   .HasColumnType("decimal(18,2)"); 

            builder.Property(p => p.Quantity)
                   .IsRequired();

            builder.Property(p => p.Rate)
                   .IsRequired();

            builder.Property(p => p.CategoryTitle)
                   .IsRequired();
        }
    }
}

