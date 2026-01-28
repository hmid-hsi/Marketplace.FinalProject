using Domain.Aggregates.UserManagementAggregates;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using static PublicTools.Constants.DatabaseConstants.Schemas;
using static PublicTools.Constants.DatabaseConstants.CheckConstraints;

namespace EFCore.Configurations.UserManagementConfigurations
{
    public class OtpConfiguration : IEntityTypeConfiguration<Otp>
    {
        public void Configure(EntityTypeBuilder<Otp> builder)
        {
            builder.ToTable(nameof(Otp), UserManagement);
            builder.ToTable(nameof(Otp), UserManagement);
            builder.ToTable(table => table.
                HasCheckConstraint(
                    SetOnlyNumericalCheckConstraint(nameof(Otp.PinCode), ReturnValueTypes.ScriptTitle),
                    SetOnlyNumericalCheckConstraint(nameof(Otp.PinCode), ReturnValueTypes.ScriptCode)));

            builder.ToTable(table => table.
                HasCheckConstraint(
                    SetOnlyNumericalCheckConstraint(nameof(Otp.TargetCellphone), ReturnValueTypes.ScriptTitle),
                    SetOnlyNumericalCheckConstraint(nameof(Otp.TargetCellphone), ReturnValueTypes.ScriptCode)));

            builder.HasKey(p => p.Id);
            builder.Property(p => p.PinCode).IsRequired().HasMaxLength(4);
            builder.Property(p => p.TargetCellphone).IsRequired().HasMaxLength(11);
            builder.Property(p => p.ExpirationTime).IsRequired();
            builder.Property(p => p.ExpirationDate).IsRequired();
            builder.Property(p => p.IsUsed).IsRequired().HasDefaultValue(false);
            builder.Property(p => p.UsedTime).IsRequired();
            builder.Property(p => p.UsedDate).IsRequired();
            builder.Property(p => p.DateCreatedLatin).IsRequired();
            builder.Property(p => p.DateCreatedPersian).IsRequired();
        }
    }
}
