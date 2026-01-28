using Domain.Aggregates.UserManagementAggregates;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PublicTools.Constants;
namespace EFCore.Configurations.UserManagementConfigurations
{
    public class RoleConfiguration : IEntityTypeConfiguration<Role>
    {
        public void Configure(EntityTypeBuilder<Role> builder)
        {
            builder.ToTable(nameof(Role)); 

            builder.HasKey(r => r.Id);

            builder.Property(r => r.Name)
                   .IsRequired()
                   .HasMaxLength(256);

            builder.Property(r => r.NormalizedName)
                   .IsRequired()
                   .HasMaxLength(256);

            builder.Property(r => r.ConcurrencyStamp)
                   .IsRequired();

            builder.HasData(
                new Role
                {
                    Id = DatabaseConstants.DefaultRoles.GodAdminId,
                    Name = DatabaseConstants.DefaultRoles.GodAdminName,
                    NormalizedName = DatabaseConstants.DefaultRoles.GodAdminNormalizedName,
                    ConcurrencyStamp = DatabaseConstants.DefaultRoles.GodAdminConcurrencyStamp
                },
                new Role
                {
                    Id = DatabaseConstants.DefaultRoles.SupportId,
                    Name = DatabaseConstants.DefaultRoles.SupportName,
                    NormalizedName = DatabaseConstants.DefaultRoles.SupportNormalizedName,
                    ConcurrencyStamp = DatabaseConstants.DefaultRoles.SupportConcurrencyStamp
                },
                new Role
                {
                    Id = DatabaseConstants.DefaultRoles.ManagerId,
                    Name = DatabaseConstants.DefaultRoles.ManagerName,
                    NormalizedName = DatabaseConstants.DefaultRoles.ManagerNormalizedName,
                    ConcurrencyStamp = DatabaseConstants.DefaultRoles.ManagerConcurrencyStamp
                },
                new Role
                {
                    Id = DatabaseConstants.DefaultRoles.CustomerId,
                    Name = DatabaseConstants.DefaultRoles.CustomerName,
                    NormalizedName = DatabaseConstants.DefaultRoles.CustomerNormalizedName,
                    ConcurrencyStamp = DatabaseConstants.DefaultRoles.CustomerConcurrencyStamp
                }
            );
        }
    }
}
