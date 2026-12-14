using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PalidArt.Core.Entities;

namespace PalidArt.DAL.Configurations;

public class TeamMemberConfiguration : IEntityTypeConfiguration<TeamMember>
{
    public void Configure(EntityTypeBuilder<TeamMember> builder)
    {
        builder.HasKey(t => t.Id);

        builder.Property(t => t.FullName)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(t => t.Position)
            .HasMaxLength(150)
            .IsRequired();
    }
}
