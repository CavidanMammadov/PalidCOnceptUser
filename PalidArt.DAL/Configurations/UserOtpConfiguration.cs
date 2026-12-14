using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PalidArt.Core.Entities;

namespace PalidArt.DAL.Configurations;

public class UserOtpConfiguration : IEntityTypeConfiguration<UserOtp>
{
    public void Configure(EntityTypeBuilder<UserOtp> builder)
    {
        // SMS vasitəsilə OTP gəldikdə Email NULL olacaq
        builder.Property(x => x.Email)
            .IsRequired(false)
            .HasMaxLength(150);

        // Email vasitəsilə OTP gəldikdə PhoneNumber NULL olacaq
        builder.Property(x => x.PhoneNumber)
            .IsRequired(false)
            .HasMaxLength(32);

        builder.Property(x => x.Code)
            .IsRequired()
            .HasMaxLength(256);
    }
}