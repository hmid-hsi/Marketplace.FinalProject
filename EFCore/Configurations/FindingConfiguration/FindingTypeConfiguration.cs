using Domain.Aggregates.FindingAggregates;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PublicTools.Constants;

namespace EFCore.Configurations.FindingConfiguration
{
    public class FindingTypeConfiguration : IEntityTypeConfiguration<FindingType>
    {

        public void Configure(EntityTypeBuilder<FindingType> builder)
        {
            builder.ToTable(nameof(FindingType), DatabaseConstants.Schemas.Finding)
                .HasOne<FindingType>(g => g.Parent)
                .WithMany(g => g.FindingTypes).HasForeignKey(s => s.ParentId)
                .OnDelete(DeleteBehavior.Restrict);
            builder.HasKey(p => p.Id);
            builder.Property(p => p.Title).IsRequired();
        }
    }
}
