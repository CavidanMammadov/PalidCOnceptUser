using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PalidArt.Core.Entities;

namespace PalidArt.DAL.Configurations;

public class EmailOtpConfiguration : IEntityTypeConfiguration<UserOtp>
{
    public void Configure(EntityTypeBuilder<UserOtp> builder)
    {
        // 1. C?dv?l ad�n� strukturunuza uy�un saxlay�r�q
        builder.ToTable("EmailOtps");

        // 2. Email v? PhoneNumber NULL ola bil?r (IsRequired S�L�N�B)
        builder.Property(otp => otp.Email)
            .HasMaxLength(320)
            .IsRequired(false);

        builder.Property(otp => otp.PhoneNumber)
            .HasMaxLength(32)
            .IsRequired(false);

        builder.Property(otp => otp.Code)
            .HasMaxLength(256)
            .IsRequired();

        builder.Property(otp => otp.ExpireAt).IsRequired();
        builder.Property(otp => otp.CreatedAt).IsRequired();
        builder.Property(otp => otp.AttemptCount).IsRequired();

        // 3. Axtar��lar� s�r?tl?ndirm?k ���n Filtered �ndeksl?r
        builder.HasIndex(otp => new { otp.Email, otp.CreatedAt })
            .HasFilter("[Email] IS NOT NULL");

        builder.HasIndex(otp => new { otp.PhoneNumber, otp.CreatedAt })
            .HasFilter("[PhoneNumber] IS NOT NULL");
    }
}