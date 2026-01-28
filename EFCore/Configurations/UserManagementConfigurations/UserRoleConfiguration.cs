using Domain.Aggregates.UserManagementAggregates;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PublicTools.Constants;

namespace EFCore.Configurations.UserManagementConfigurations
{
    public class UserRoleConfiguration : IEntityTypeConfiguration<UserRole>
    {
        public void Configure(EntityTypeBuilder<UserRole> builder)
        {
            builder.ToTable(nameof(UserRole))
                .HasData(
                    new UserRole() { UserId = DatabaseConstants.GodAdminUsers.HosseiniUserId, RoleId = DatabaseConstants.DefaultRoles.GodAdminId }
                );
            builder.HasKey(p => new
            {
                p.UserId,
                p.RoleId,
            });
        }
    }
}
