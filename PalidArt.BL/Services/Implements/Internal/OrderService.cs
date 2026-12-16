using System.Globalization;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using PalidArt.BL.Common.Wrappers;
using PalidArt.BL.DTOs.Order;
using PalidArt.BL.Services.Abstracts.Internal;
using PalidArt.Core.Entities;
using PalidArt.Core.Enums;
using PalidArt.DAL.Context;

namespace PalidArt.BL.Services.Implements.Internal;

public class OrderService(
    PalidArtDbContext context,
    IConfiguration configuration,
    IOrderNotificationService notificationService) : IOrderService
{
    public async Task<Response<OrderResponse>> CheckoutAsync(string? userId, string? guestId, CheckoutRequest request)
    {
        var items = await GetOrderableItemsAsync(userId, guestId);
        var hasUser = !string.IsNullOrWhiteSpace(userId);
        var actor = (hasUser ? userId : guestId)!;

        var order = new Order
        {
            Id = Guid.NewGuid(),
            UserId = hasUser ? userId : null,
            GuestId = hasUser ? null : guestId,
            CustomerName = request.CustomerName.Trim(),
            CustomerPhone = request.CustomerPhone.Trim(),
            CustomerNotes = request.CustomerNotes,
            Status = OrderStatuses.Pending,
            CreatedBy = actor,
            // Qiymət həmişə serverdə hesablanır
            Items = items.Select(i => new OrderItem
            {
                Id = Guid.NewGuid(),
                ProductId = i.ProductId,
                Quantity = i.Quantity,
                AdditionalNotes = i.AdditionalNotes,
                UnitPrice = i.Product.DisplayPrice,
                CreatedBy = actor
            }).ToList()
        };
        order.TotalAmount = order.Items.Sum(i => i.UnitPrice * i.Quantity);

        var itemIds = items.Select(i => i.Id).ToList();

        // EnableRetryOnFailure aktiv olduğu üçün transaction execution strategy daxilində açılır
        var strategy = context.Database.CreateExecutionStrategy();
        await strategy.ExecuteAsync(async () =>
        {
            await using var transaction = await context.Database.BeginTransactionAsync();

            // Düyməyə iki dəfə basılsa, səbət sətirlərini yalnız bir sorğu "götürə" bilər
            var claimed = await context.BasketItems
                .Where(i => itemIds.Contains(i.Id) && !i.IsDeleted)
                .ExecuteUpdateAsync(s => s
                    .SetProperty(i => i.IsDeleted, true)
                    .SetProperty(i => i.DeletedAt, DateTime.UtcNow)
                    .SetProperty(i => i.DeletedBy, "Checkout"));

            if (claimed != itemIds.Count)
                throw new InvalidOperationException("Səbət dəyişib və ya sifariş artıq göndərilib. Səhifəni yeniləyin.");

            if (context.Entry(order).State == EntityState.Detached)
                context.Orders.Add(order);

            await context.SaveChangesAsync(acceptAllChangesOnSuccess: false);
            await transaction.CommitAsync();
        });
        context.ChangeTracker.AcceptAllChanges();

        await notificationService.NotifyNewOrderAsync(order.Id);

        return Response<OrderResponse>.GetSuccessResponse(new OrderResponse
        {
            OrderId = order.Id,
            OrderNumber = order.Id.ToString("N")[..8].ToUpperInvariant(),
            TotalAmount = order.TotalAmount,
            Status = order.Status.ToString()
        }, "Sifarişiniz qəbul olundu. Sizinlə əlaqə saxlanılacaq.");
    }

    public async Task<Response<WhatsAppOrderDTO>> GetWhatsAppOrderAsync(
        string? userId, string? guestId, CancellationToken ct = default)
    {
        var items = await GetOrderableItemsAsync(userId, guestId, ct);
        var phone = await GetWhatsAppNumberAsync(ct);

        var az = CultureInfo.InvariantCulture;
        var text = new StringBuilder("Salam! Aşağıdakı məhsulları sifariş vermək istəyirəm.\n\n*Qaimə*\n");
        decimal total = 0;

        for (var n = 0; n < items.Count; n++)
        {
            var item = items[n];
            var price = item.Product.DisplayPrice;
            var sum = price * item.Quantity;
            total += sum;

            text.Append(az, $"{n + 1}. {item.Product.Name}\n   {item.Quantity} ədəd x {price:0.00} = {sum:0.00} AZN\n");
            if (!string.IsNullOrWhiteSpace(item.AdditionalNotes))
                text.Append(az, $"   Qeyd: {item.AdditionalNotes}\n");
        }

        text.Append(az, $"\n*Cəmi: {total:0.00} AZN*");
        var message = text.ToString();

        return Response<WhatsAppOrderDTO>.GetSuccessResponse(new WhatsAppOrderDTO
        {
            Url = $"https://wa.me/{phone}?text={Uri.EscapeDataString(message)}",
            Message = message,
            TotalAmount = total
        }, "WhatsApp qaiməsi hazırdır.");
    }

    // Aktiv səbət sətirləri; səbət boşdursa və ya satışda olmayan məhsul varsa xəta
    private async Task<List<BasketItem>> GetOrderableItemsAsync(string? userId, string? guestId, CancellationToken ct = default)
    {
        var hasUser = !string.IsNullOrWhiteSpace(userId);
        if (!hasUser && string.IsNullOrWhiteSpace(guestId))
            throw new InvalidOperationException("Səbət boşdur.");

        var items = await context.BasketItems
            .AsNoTracking()
            .Include(i => i.Product)
            .Where(i => !i.IsDeleted && !i.Basket.IsDeleted &&
                        (hasUser ? i.Basket.UserId == userId : i.Basket.GuestId == guestId))
            .OrderBy(i => i.CreatedAt)
            .ToListAsync(ct);

        if (items.Count == 0)
            throw new InvalidOperationException("Səbət boşdur.");

        var unavailable = items.FirstOrDefault(i => !i.Product.IsActive);
        if (unavailable is not null)
            throw new InvalidOperationException(
                $"\"{unavailable.Product.Name}\" artıq satışda deyil. Zəhmət olmasa onu səbətdən silin.");

        return items;
    }

    // Əvvəlcə WhatsApp:Number, boşdursa admin paneldəki əlaqə nömrəsi
    private async Task<string> GetWhatsAppNumberAsync(CancellationToken ct)
    {
        var number = configuration["WhatsApp:Number"];
        if (string.IsNullOrWhiteSpace(number))
        {
            var contact = await context.ContactInfos.AsNoTracking().FirstOrDefaultAsync(ct);
            number = contact?.PhoneNumbers.FirstOrDefault();
        }

        var digits = new string((number ?? "").Where(char.IsAsciiDigit).ToArray());

        // Yerli format (0501234567) -> beynəlxalq (994501234567)
        if (digits.Length == 10 && digits[0] == '0')
            digits = "994" + digits[1..];

        if (digits.Length < 10)
            throw new InvalidOperationException("WhatsApp nömrəsi təyin edilməyib.");

        return digits;
    }
}
