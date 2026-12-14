using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PalidArt.Core.Entities.Identity;

namespace PalidArt.DAL.Configurations;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        // 1. Sahələri IsRequired(false) edirik ki, NULL qəbul edə bilsinlər
        builder.Property(user => user.Email)
            .HasMaxLength(320)
            .IsRequired(false);

        builder.Property(user => user.PhoneNumber)
            .HasMaxLength(32)
            .IsRequired(false);

        builder.Property(user => user.UserName)
            .HasMaxLength(100)
            .IsRequired(false);

        builder.Property(user => user.FullName)
            .HasMaxLength(200)
            .IsRequired(false);

        // 2. Filtered Unique Index: Yalnız NULL OLMAYAN dəyərlər üçün uniquelik yoxlanır
        builder.HasIndex(user => user.Email)
            .IsUnique()
            .HasFilter("[Email] IS NOT NULL");

        builder.HasIndex(user => user.PhoneNumber)
            .IsUnique()
            .HasFilter("[PhoneNumber] IS NOT NULL");
    }
}