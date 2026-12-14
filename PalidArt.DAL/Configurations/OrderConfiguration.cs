using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PalidArt.Core.Entities;

namespace PalidArt.Infrastructure.Configurations;

public class OrderConfiguration : IEntityTypeConfiguration<Order>
{
    public void Configure(EntityTypeBuilder<Order> builder)
    {
        builder.ToTable("Orders");

        builder.HasKey(o => o.Id);

        builder.Property(o => o.UserId)
            .HasMaxLength(450); // Identity UserId ilə uyğun

        builder.Property(o => o.GuestId)
            .HasMaxLength(100);

        builder.Property(o => o.CustomerName)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(o => o.CustomerPhone)
            .IsRequired()
            .HasMaxLength(20);

        builder.Property(o => o.RecipientPhone)
            .IsRequired()
            .HasMaxLength(20);

        builder.Property(o => o.DeliveryMethod)
            .IsRequired()
            .HasConversion<string>()
            .HasMaxLength(50);

        builder.Property(o => o.DeliveryAdress)
            .HasMaxLength(500);

        builder.Property(o => o.DeliveryInterval)
            .HasMaxLength(50);

        builder.Property(o => o.CardMessage)
            .HasMaxLength(1000);

        builder.Property(o => o.CustomerNotes)
            .HasMaxLength(1024);

        builder.Property(o => o.ItemsTotal)
            .HasColumnType("decimal(18,2)");

        builder.Property(o => o.DeliveryFee)
            .HasColumnType("decimal(18,2)");

        builder.Property(o => o.TotalAmount)
            .HasColumnType("decimal(18,2)");

        builder.Property(o => o.Status)
            .IsRequired()
            .HasConversion<string>()
            .HasMaxLength(30);

        builder.HasMany(o => o.Items)
            .WithOne(i => i.Order)
            .HasForeignKey(i => i.OrderId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(o => o.UserId);
        builder.HasIndex(o => o.GuestId);
        builder.HasIndex(o => o.Status);
    }
}
