using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using PalidArt.BL.Common;
using PalidArt.BL.Common.Models.PaymentModels.Response;
using PalidArt.BL.Common.Wrappers;
using PalidArt.BL.DTOs.Order;
using PalidArt.BL.Exceptions.Common;
using PalidArt.BL.Services.Abstracts.External;
using PalidArt.BL.Services.Abstracts.Internal;
using PalidArt.Core.Entities;
using PalidArt.Core.Enums;
using PalidArt.DAL.Context;

namespace PalidArt.BL.Services.Implements.Internal;

public class OrderService : IOrderService
{
    private const decimal FixedZoneFee = 15m;
    private const decimal ManagerAssignedBaseFee = 20m;

    // Kapital-ın sorğuda "uğursuz və qəti" saydığı statuslar. Real adları Kapital sənədinə görə yoxlayın.
    private static readonly string[] TerminalFailureStatuses =
        ["Declined", "Canceled", "Cancelled", "Expired", "Rejected"];

    private readonly PalidArtDbContext _context;
    private readonly IKapitalPaymentService _kapitalPaymentService;
    private readonly ILogger<OrderService> _logger;
    private readonly IOrderNotificationService _notificationService;
    private readonly string _frontBaseUrl;
    private readonly string? _callbackBaseUrl;

    public OrderService(
        PalidArtDbContext context,
        IKapitalPaymentService kapitalPaymentService,
        IConfiguration configuration,
        ILogger<OrderService> logger,
        IOrderNotificationService notificationService)
    {
        _notificationService = notificationService;
        _context = context;
        _kapitalPaymentService = kapitalPaymentService;
        _logger = logger;
        _frontBaseUrl = (configuration["FrontBaseUrl"] ?? "http://localhost:5173").TrimEnd('/');
        var cb = configuration["Payment:CallbackBaseUrl"];
        _callbackBaseUrl = string.IsNullOrWhiteSpace(cb) ? null : cb.TrimEnd('/');
    }

    /// <summary>
    /// Bankın müştərini qaytaracağı front ünvanı. Yerli / daxili şəbəkə ünvanından (localhost, 192.168.x.x və s.)
    /// gələn sorğuda həmin ünvan götürülür — IP və ya port dəyişəndə konfiqurasiyanı əl ilə düzəltmək lazım olmur.
    /// Digər (ictimai) ünvanlarda yalnız konfiqurasiyadakı FrontBaseUrl istifadə olunur.
    /// </summary>
    private string ResolveFrontBaseUrl(string? origin)
    {
        if (!string.IsNullOrWhiteSpace(origin)
            && Uri.TryCreate(origin, UriKind.Absolute, out var uri)
            && (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps)
            && IsLocalOrPrivateHost(uri.Host))
        {
            return uri.GetLeftPart(UriPartial.Authority).TrimEnd('/');
        }

        return _frontBaseUrl;
    }

    private static bool IsLocalOrPrivateHost(string host)
    {
        if (host.Equals("localhost", StringComparison.OrdinalIgnoreCase))
            return true;

        if (!System.Net.IPAddress.TryParse(host, out var ip))
            return false;

        if (System.Net.IPAddress.IsLoopback(ip))
            return true;

        var b = ip.GetAddressBytes();
        if (b.Length != 4)
            return false;

        return b[0] == 10
            || (b[0] == 172 && b[1] >= 16 && b[1] <= 31)
            || (b[0] == 192 && b[1] == 168);
    }

    private static decimal CalculateDeliveryFee(DeliveryMethod method, string? address)
    {
        return method switch
        {
            DeliveryMethod.PickupFromStore => 0m,
            DeliveryMethod.FixedZoneCourier => FixedZoneFee,
            DeliveryMethod.ManagerAssignedCourier => ManagerAssignedBaseFee,
            _ => throw new InvalidOperationException("Naməlum çatdırılma üsulu.")
        };
    }

    public IReadOnlyList<DeliveryFeeDTO> GetDeliveryFees()
        => Enum.GetValues<DeliveryMethod>()
            .Select(m => new DeliveryFeeDTO { Method = m.ToString(), Fee = CalculateDeliveryFee(m, null) })
            .ToList();

    public async Task<Response<KapitalCreateOrderResponse>> CheckoutAsync(
        string? userId, string? guestId, CheckoutRequest request)
    {
        if (string.IsNullOrWhiteSpace(userId) && string.IsNullOrWhiteSpace(guestId))
            throw new InvalidOperationException("İstifadəçi identifikasiya oluna bilmədi.");

        if (!request.AgreedToTerms)
            throw new InvalidOperationException("Təklif Sazişini qəbul etmək lazımdır.");

        if (request.DeliveryMethod != DeliveryMethod.PickupFromStore && string.IsNullOrWhiteSpace(request.DeliveryAddress))
            throw new InvalidOperationException("Çatdırılma ünvanı tələb olunur.");

        // Bakı vaxtı (UTC+4) ilə bu günə qədər olan tarixlər qəbul edilmir
        var bakuToday = DateTime.UtcNow.AddHours(4).Date;
        if (request.DeliveryDate.Date < bakuToday)
            throw new InvalidOperationException("Çatdırılma tarixi keçmişdə ola bilməz.");

        var hasUser = !string.IsNullOrWhiteSpace(userId);

        var basket = await _context.Baskets
            .Include(b => b.Items.Where(i => !i.IsDeleted))
                .ThenInclude(i => i.Product)
                    .ThenInclude(p => p.Sizes)
            .FirstOrDefaultAsync(b => !b.IsDeleted &&
                (hasUser ? b.UserId == userId : b.GuestId == guestId));

        if (basket is null || basket.Items.Count == 0)
            throw new InvalidOperationException("Səbət boşdur.");

        var order = new Order
        {
            Id = Guid.NewGuid(),
            UserId = hasUser ? userId : null,
            GuestId = hasUser ? null : guestId,
            CustomerName = request.CustomerName,
            CustomerPhone = request.CustomerPhone,
            CustomerNotes = request.CustomerNotes,
            RecipientPhone = string.IsNullOrWhiteSpace(request.RecipientPhone)
                ? request.CustomerPhone
                : request.RecipientPhone,
            DeliveryMethod = request.DeliveryMethod,
            DeliveryAdress = request.DeliveryAddress,
            DeliveryTime = request.DeliveryDate,
            DeliveryInterval = request.DeliveryInterval,
            CardMessage = request.CardMessage,
            IsAnonymous = request.IsAnonymous,
            Status = OrderStatuses.Pending,
            CreatedBy = userId ?? guestId ?? "Guest"
        };

        decimal itemsTotal = 0;

        foreach (var item in basket.Items)
        {
            // Silinmiş və ya deaktiv məhsul sifariş edilə bilməz
            if (item.Product is null || item.Product.IsDeleted || !item.Product.IsActive)
                throw new InvalidOperationException(
                    $"Səbətdəki \"{item.Product?.Name ?? "məhsul"}\" artıq satışda deyil. Zəhmət olmasa onu səbətdən silin.");

            if (item.Quantity <= 0)
                throw new InvalidOperationException("Məhsul sayı düzgün deyil.");

            // Qiymət həmişə serverdə, seçilmiş ölçüyə və əlavələrə (balon/hədiyyə) görə hesablanır
            var unitPrice = ProductPricing.ResolveUnitPrice(item.Product, item.SelectedSize)
                + ProductPricing.ResolveExtrasPrice(item.HasBalloons, item.Gift);
            itemsTotal += unitPrice * item.Quantity;

            order.Items.Add(new OrderItem
            {
                Id = Guid.NewGuid(),
                ProductId = item.ProductId,
                Quantity = item.Quantity,
                SelectedSize = item.SelectedSize,
                AdditionalNotes = item.AdditionalNotes,
                UnitPrice = unitPrice
            });
        }

        order.ItemsTotal = itemsTotal;
        order.DeliveryFee = CalculateDeliveryFee(request.DeliveryMethod, request.DeliveryAddress);
        order.TotalAmount = order.ItemsTotal + order.DeliveryFee;

        // 1) Sifariş əvvəlcə Pending olaraq yazılır (ödəniş gateway-ində yetim sifariş qalmasın)
        _context.Orders.Add(order);
        await _context.SaveChangesAsync();

        // 2) Ödəniş sifarişi yaradılır
        KapitalCreateOrderResponse orderResponse;
        try
        {
            orderResponse = await _kapitalPaymentService.CreateOrderAsync(
                order.TotalAmount,
                $"PalidArt Flowers - Sifariş #{order.Id}",
                // Backend callback təyin olunubsa bank əvvəl ona qayıdır (statusu yoxlayıb frontend səhifəsinə yönləndirir),
                // yoxsa əvvəlki kimi frontend-in /confirm-payment səhifəsinə
                _callbackBaseUrl is not null
                    ? $"{_callbackBaseUrl}/api/Orders/payment-callback"
                    : $"{ResolveFrontBaseUrl(request.FrontOrigin)}/confirm-payment");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Kapital ödəniş sifarişi yaradıla bilmədi. OrderId: {OrderId}", order.Id);
            order.Status = OrderStatuses.Cancelled;
            await _context.SaveChangesAsync();
            await _notificationService.NotifyOrderFailedAsync(order.Id, "Ödəniş sistemində sifariş yaradıla bilmədi");
            throw;
        }

        // 3) Ödəniş tarixçəsi. Səbət burada SİLİNMİR, yalnız ödəniş təsdiqlənəndə təmizlənir.
        _context.OrderHistories.Add(new OrderHistory
        {
            Id = Guid.NewGuid(),
            OrderId = order.Id,
            PaymentOrderId = orderResponse.Order.Id,
            PaymentPassword = orderResponse.Order.Password,
            Amount = order.TotalAmount,
            Status = "Pending",
            IsFinished = false,
            CreatedAt = DateTime.UtcNow
        });

        await _context.SaveChangesAsync();

        return Response<KapitalCreateOrderResponse>.GetSuccessResponse(orderResponse, "Ödəniş üçün uğurla yönləndirildi.");
    }

    public async Task<Response<OrderResponse>> ConfirmPaymentAsync(ConfirmPaymentDTO confirmDTO)
    {
        var orderHistory = await _context.OrderHistories
            .Include(oh => oh.Order)
            .FirstOrDefaultAsync(oh => oh.PaymentOrderId == confirmDTO.OrderId)
            ?? throw new NotFoundException("Ödəniş tarixçəsi tapılmadı.");

        var order = orderHistory.Order ?? throw new NotFoundException("Sifariş tapılmadı.");

        // İdempotentlik: artıq uğurla təsdiqlənibsə eyni nəticəni qaytarırıq
        if (orderHistory.IsFinished)
        {
            if (IsPaidStatus(order.Status))
                return Response<OrderResponse>.GetSuccessResponse(ToResponse(order), "Ödəniş artıq təsdiqlənib.");

            // Artıq uğursuz kimi bağlanıb: bildiriş hələ yoxdursa göndərilir (varsa notifier təkrar göndərmir)
            await _notificationService.NotifyOrderFailedAsync(order.Id,
                $"Ödəniş uğursuz oldu (bank statusu: {orderHistory.Status})");

            throw new PaymentException("Bu ödəniş artıq tamamlanmışdır.");
        }

        var orderDetails = await _kapitalPaymentService.GetOrderDetailsAsync(confirmDTO.OrderId, orderHistory.PaymentPassword);
        var paymentStatus = await _kapitalPaymentService.GetPaymentStatusAsync(orderDetails);

        if (!paymentStatus.IsPaid)
        {
            orderHistory.Status = orderDetails.Order.Status;

            // Yalnız qəti uğursuz statuslarda ləğv edirik; ödəniş hələ gözləmədədirsə sifariş toxunulmaz qalır
            if (IsTerminalFailure(orderDetails.Order.Status))
            {
                orderHistory.IsFinished = true;
                order.Status = OrderStatuses.Cancelled;
            }

            await _context.SaveChangesAsync();

            _logger.LogInformation("Ödəniş tamamlanmadı. OrderId: {OrderId}, Kapital statusu: {Status}", order.Id, orderDetails.Order.Status);

            // İstifadəçi ödəniş səhifəsindən geri qayıdıb və ödəniş tamamlanmayıb (ləğv/rədd/uğursuz):
            // SMM-ə xəbər veririk. Eyni sifariş üçün təkrar bildiriş getmir (notifier özü yoxlayır).
            await _notificationService.NotifyOrderFailedAsync(order.Id,
                IsTerminalFailure(orderDetails.Order.Status)
                    ? $"Ödəniş ləğv edildi / rədd olundu (bank statusu: {orderDetails.Order.Status})"
                    : $"Ödəniş tamamlanmadı (bank statusu: {orderDetails.Order.Status})");

            throw new PaymentException("Ödəniş tamamlanmadı və ya uğursuz oldu.");
        }

        // Ödənilən məbləğ sifariş məbləği ilə uyğun olmalıdır
        if (paymentStatus.Amount != order.TotalAmount)
        {
            orderHistory.Status = "AmountMismatch";
            orderHistory.IsFinished = true;
            await _context.SaveChangesAsync();

            await _notificationService.NotifyOrderFailedAsync(order.Id,
                $"Ödənilən məbləğ uyğun deyil (gözlənilən {order.TotalAmount:0.00}, ödənilən {paymentStatus.Amount:0.00}) - əl ilə yoxlayın");

            // Sifariş Pending qalır: pul çıxıb, admin əl ilə yoxlamalıdır
            _logger.LogCritical(
                "ÖDƏNİŞ MƏBLƏĞİ UYĞUN DEYİL! OrderId: {OrderId}, KapitalOrderId: {KapitalOrderId}, Gözlənilən: {Expected}, Ödənilən: {Paid}",
                order.Id, confirmDTO.OrderId, order.TotalAmount, paymentStatus.Amount);

            throw new PaymentException("Ödənilən məbləğ sifariş məbləği ilə uyğun gəlmir.");
        }

        // EnableRetryOnFailure aktiv olduğu üçün əl ilə açılan transaction execution strategy daxilində olmalıdır
        var strategy = _context.Database.CreateExecutionStrategy();

        return await strategy.ExecuteAsync(async () =>
        {
            await using var transaction = await _context.Database.BeginTransactionAsync();

            // Atomik "claim": paralel iki sorğudan yalnız biri IsFinished-i false-dan true-ya çevirə bilər
            var claimed = await _context.OrderHistories
                .Where(oh => oh.Id == orderHistory.Id && !oh.IsFinished)
                .ExecuteUpdateAsync(s => s
                    .SetProperty(oh => oh.IsFinished, true)
                    .SetProperty(oh => oh.Status, "Paid"));

            if (claimed == 0)
            {
                // Başqa sorğu artıq təsdiqləyib
                await transaction.RollbackAsync();
                await _context.Entry(order).ReloadAsync();

                if (IsPaidStatus(order.Status))
                    return Response<OrderResponse>.GetSuccessResponse(ToResponse(order), "Ödəniş artıq təsdiqlənib.");

                throw new PaymentException("Bu ödəniş artıq tamamlanmışdır.");
            }

            orderHistory.IsFinished = true;
            orderHistory.Status = "Paid";
            order.Status = OrderStatuses.Paid;

            // Səbətdən yalnız bu sifarişə daxil olan məhsulları silirik (soft delete).
            // Checkout-dan sonra səbətə əlavə olunanlar toxunulmaz qalır.
            var orderedKeys = await _context.Set<OrderItem>()
                .Where(oi => oi.OrderId == order.Id)
                .Select(oi => new { oi.ProductId, oi.SelectedSize })
                .ToListAsync();

            var orderedProductIds = orderedKeys.Select(k => k.ProductId).Distinct().ToList();

            var candidateItems = await _context.BasketItems
                .Where(i => !i.IsDeleted && !i.Basket.IsDeleted &&
                    orderedProductIds.Contains(i.ProductId) &&
                    ((order.UserId != null && i.Basket.UserId == order.UserId) ||
                     (order.UserId == null && order.GuestId != null && i.Basket.GuestId == order.GuestId)))
                .ToListAsync();

            var now = DateTime.UtcNow;
            foreach (var basketItem in candidateItems.Where(i =>
                         orderedKeys.Any(k => k.ProductId == i.ProductId && k.SelectedSize == i.SelectedSize)))
            {
                basketItem.IsDeleted = true;
                basketItem.DeletedAt = now;
                basketItem.DeletedBy = "PaymentConfirmed";
            }

            await _context.SaveChangesAsync();
            await transaction.CommitAsync();

            // SMM-ə email + admin panelə SignalR bildirişi (xəta ödəniş cavabını pozmur)
            await _notificationService.NotifyNewOrderAsync(order.Id);

            return Response<OrderResponse>.GetSuccessResponse(ToResponse(order), "Ödəniş uğurla təsdiqləndi, sifarişiniz qəbul olundu!");
        });
    }

    private static bool IsPaidStatus(OrderStatuses status)
        => status is OrderStatuses.Paid or OrderStatuses.Confirmed or OrderStatuses.Delivered;

    private static bool IsTerminalFailure(string? status)
        => status is not null && TerminalFailureStatuses.Contains(status, StringComparer.OrdinalIgnoreCase);

    private static OrderResponse ToResponse(Order order) => new()
    {
        OrderId = order.Id,
        ItemsTotal = order.ItemsTotal,
        DeliveryFee = order.DeliveryFee,
        TotalAmount = order.TotalAmount,
        Status = order.Status.ToString()
    };
}

