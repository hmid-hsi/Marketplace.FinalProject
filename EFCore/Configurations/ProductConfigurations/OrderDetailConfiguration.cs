using Domain.Aggregates.ProductAggregates;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations
{
    public class OrderDetailConfiguration : IEntityTypeConfiguration<OrderDetail>
    {
        public void Configure(EntityTypeBuilder<OrderDetail> builder)
        {

            builder.ToTable("OrderDetails");

            builder.HasKey(od => od.Id);

            builder.Property(od => od.Id)
                   .ValueGeneratedOnAdd();

            builder.Property(od => od.Quantity)
                   .IsRequired();

            //builder.Property(od => od.UnitPrice)
            //       .IsRequired()
            //       .HasColumnType("decimal(18,2)");

            builder.Property(od => od.Discount)
                   .HasColumnType("decimal(18,2)");

            builder.Property(od => od.IsPaid)
                   .HasConversion<byte>()     
                   .IsRequired();

            //builder.HasOne(od => od.Product)
            //       .WithMany()
            //       .HasForeignKey(od => od.ProductId)
            //       .OnDelete(DeleteBehavior.Restrict);    

            builder.Property(od => od.ProductId)
                   .IsRequired();

            builder.HasOne(od => od.User)
                   .WithMany()
                   .HasForeignKey(od => od.UserId)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}

