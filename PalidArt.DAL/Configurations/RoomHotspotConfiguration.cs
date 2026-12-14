using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PalidArt.Core.Entities;

namespace PalidArt.DAL.Configurations;

public class RoomHotspotConfiguration : IEntityTypeConfiguration<RoomHotspot>
{
    public void Configure(EntityTypeBuilder<RoomHotspot> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Label).IsRequired().HasMaxLength(100);
        builder.Property(x => x.Description).HasMaxLength(500);
        builder.Property(x => x.X).HasPrecision(5, 2);
        builder.Property(x => x.Y).HasPrecision(5, 2);
        builder.HasOne(x => x.Room).WithMany(x => x.Hotspots).HasForeignKey(x => x.RoomId).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(x => x.Product).WithMany().HasForeignKey(x => x.ProductId).OnDelete(DeleteBehavior.Restrict);
        builder.HasQueryFilter(x => !x.IsDeleted);
    }
}
