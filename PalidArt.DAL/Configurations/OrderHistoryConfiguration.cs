using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PalidArt.Core.Entities;

namespace PalidArt.Infrastructure.Configurations;

public class OrderHistoryConfiguration : IEntityTypeConfiguration<OrderHistory>
{
    public void Configure(EntityTypeBuilder<OrderHistory> builder)
    {
        builder.ToTable("OrderHistories");

        builder.HasKey(oh => oh.Id);

        builder.Property(oh => oh.Amount)
            .HasColumnType("decimal(18,2)");

        // Bir bank sifarişi yalnız bir dəfə qeyd oluna bilər, təsdiq zamanı da bu sütunla axtarılır
        builder.HasIndex(oh => oh.PaymentOrderId)
            .IsUnique();
    }
}
