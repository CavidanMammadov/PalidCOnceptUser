using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PalidArt.Core.Entities;

namespace PalidArt.DAL.Configurations;

public class ProductTranslationConfiguration : IEntityTypeConfiguration<ProductTranslation>
{
    public void Configure(EntityTypeBuilder<ProductTranslation> builder)
    {
        builder.HasKey(pt => pt.Id);

        builder.Property(pt => pt.LanguageCode)
            .IsRequired()
            .HasMaxLength(10);

        builder.Property(pt => pt.Name)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(pt => pt.Description)
            .HasMaxLength(2000);

        // Bir məhsulun eyni dildə 2 tərcüməsi ola bilməz (Unikallıq Və Axtarış İndeksi)
        builder.HasIndex(pt => new { pt.ProductId, pt.LanguageCode }).IsUnique();

        // Axtarış sürətini artırmaq üçün Name və LanguageCode üzrə indeks
        builder.HasIndex(pt => new { pt.LanguageCode, pt.Name });
    }
}