using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PalidArt.Core.Entities;

namespace PalidArt.DAL.Configurations;
public class TestimonialConfiguration : IEntityTypeConfiguration<Testimonial>
{
    public void Configure(EntityTypeBuilder<Testimonial> builder)
    {
        builder.HasKey(t => t.Id);

        builder.Property(t => t.FullName)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(t => t.City)
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(t => t.Comment)
            .HasMaxLength(500)
            .IsRequired();

        builder.Property(t => t.Rating)
            .HasDefaultValue(5);
    }
}