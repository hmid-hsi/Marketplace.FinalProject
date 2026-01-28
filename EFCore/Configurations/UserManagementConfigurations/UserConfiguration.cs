using Domain.Aggregates.UserManagementAggregates;
using Domain.Aggregates.ProductAggregates;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PublicTools.Constants;

namespace EFCore.Configurations.UserManagementConfigurations
{
    public class UserConfiguration : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            builder.ToTable("AspNetUsers");

            builder.HasKey(u => u.Id);

            builder.HasIndex(u => u.NormalizedUserName).IsUnique();
            builder.HasIndex(u => u.NormalizedEmail).IsUnique();

            builder.Property(u => u.FirstName)
                   .HasMaxLength(100)
                   .IsRequired(false);

            builder.Property(u => u.LastName)
                   .HasMaxLength(100)
                   .IsRequired(false);

            builder.Property(u => u.UserName)
                   .HasMaxLength(256);

            builder.Property(u => u.Email)
                   .HasMaxLength(256);

            builder.Property(u => u.PasswordHash)
                   .HasMaxLength(500);

            builder.Property(u => u.CellPhone)
                   .HasMaxLength(20);

            builder.Property(u => u.Location)
                   .HasMaxLength(200);

            builder.Property(u => u.IsDeleted)
                   .HasDefaultValue(false);

            builder.Property(u => u.DateSoftDeletedLatin)
                   .IsRequired();

            builder.Property(u => u.DateSoftDeletedPersian)
                   .HasMaxLength(50);

            builder.Property(p => p.DateCreatedLatin)
                   .IsRequired();

            builder.Property(u => u.DateCreatedPersian)
                   .HasMaxLength(50);

            builder.HasData(
                new User
                {
                    Id = DatabaseConstants.GodAdminUsers.HosseiniUserId,
                    FirstName = DatabaseConstants.GodAdminUsers.HosseiniFirstName,
                    LastName = DatabaseConstants.GodAdminUsers.HosseiniLastName,
                    UserName = DatabaseConstants.GodAdminUsers.HosseiniUserName,
                    NormalizedUserName = DatabaseConstants.GodAdminUsers.HosseiniUserName.ToUpper(),
                    Email = DatabaseConstants.GodAdminUsers.HosseiniEmail,
                    NormalizedEmail = DatabaseConstants.GodAdminUsers.HosseiniEmail.ToUpper(),
                    PasswordHash = "AQAAAAEAACcQAAAAEJlr4E32jT8jJ3p1LTZ8kFKb+H4CPbKBa42nOXp1z4s7VXG1H0==",
                    CellPhone = DatabaseConstants.GodAdminUsers.HosseiniCellphone,
                    DateCreatedLatin = new DateTime(2025, 11, 17),
                    DateCreatedPersian = "1404/8/25",
                    ConcurrencyStamp = "c-fixed-concurrency-stamp",
                    SecurityStamp = "s-fixed-security-stamp",
                    IsDeleted = false
                }
            );
        }
    }
}

