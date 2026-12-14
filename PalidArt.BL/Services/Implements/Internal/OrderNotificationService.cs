using System.Net.Http.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using PalidArt.API.Common.Helpers;
using PalidArt.BL.Services.Abstracts.External;
using PalidArt.BL.Services.Abstracts.Internal;
using PalidArt.Core.Entities;
using PalidArt.DAL.Context;

namespace PalidArt.BL.Services.Implements.Internal;

public class OrderNotificationService : IOrderNotificationService
{
    private readonly PalidArtDbContext _context;
    private readonly IEmailService _emailService;
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly IConfiguration _configuration;
    private readonly ILogger<OrderNotificationService> _logger;

    public OrderNotificationService(
        PalidArtDbContext context,
        IEmailService emailService,
        IHttpClientFactory httpClientFactory,
        IConfiguration configuration,
        ILogger<OrderNotificationService> logger)
    {
        _context = context;
        _emailService = emailService;
        _httpClientFactory = httpClientFactory;
        _configuration = configuration;
        _logger = logger;
    }

    public Task NotifyNewOrderAsync(Guid orderId, CancellationToken ct = default)
        => NotifyCoreAsync(orderId, null, ct);

    public Task NotifyOrderFailedAsync(Guid orderId, string reason, CancellationToken ct = default)
        => NotifyCoreAsync(orderId, string.IsNullOrWhiteSpace(reason) ? "Naməlum səbəb" : reason, ct);

    private async Task NotifyCoreAsync(Guid orderId, string? failureReason, CancellationToken ct)
    {
        var failed = failureReason is not null;

        // Eyni sifariş üçün uğursuzluq bildirişi yalnız bir dəfə (istifadəçi səhifəni yeniləyə bilər)
        if (failed)
        {
            try
            {
                if (await _context.Notifications.AnyAsync(n => n.OrderId == orderId && n.Type == "OrderFailed", ct))
                    return;
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Təkrar bildiriş yoxlanışı alınmadı (Notifications cədvəli varmı?)");
            }
        }
        var smmEmail = _configuration["Notification:SmmEmail"];
        var emailSent = false;
        string? errorMessage = null;
        string shortId = orderId.ToString("N")[..8].ToUpperInvariant();
        string customerName = "";
        decimal total = 0;
        string customerPhone = "";
        string? recipientPhone = null;
        var itemsPayload = new List<object>();

        try
        {
            var order = await _context.Orders
                .AsNoTracking()
                .Include(o => o.Items).ThenInclude(i => i.Product)
                .FirstOrDefaultAsync(o => o.Id == orderId, ct);

            if (order is null)
            {
                _logger.LogWarning("SMM bildirişi: sifariş tapılmadı. OrderId: {OrderId}", orderId);
                return;
            }

            customerName = order.CustomerName;
            total = order.TotalAmount;
            customerPhone = order.CustomerPhone;
            recipientPhone = order.RecipientPhone;
            itemsPayload = order.Items
                .Where(i => !i.IsDeleted)
                .Select(i => (object)new
                {
                    name = i.Product?.Name ?? "Məhsul",
                    size = i.SelectedSize?.ToString(),
                    quantity = i.Quantity,
                    unitPrice = i.UnitPrice
                })
                .ToList();

            if (string.IsNullOrWhiteSpace(smmEmail))
                throw new InvalidOperationException("Notification:SmmEmail konfiqurasiyada təyin edilməyib.");

            var items = order.Items
                .Where(i => !i.IsDeleted)
                .Select(i => (i.Product?.Name ?? "Məhsul", i.SelectedSize?.ToString(), i.Quantity, i.UnitPrice))
                .ToList();

            var body = EmailBodyMaker.GetNewOrderMailBody(
                shortId, order.CustomerName, order.CustomerPhone, order.RecipientPhone,
                order.DeliveryMethod.ToString(), order.DeliveryAdress, order.DeliveryTime,
                order.DeliveryInterval, order.CardMessage, order.IsAnonymous, order.CustomerNotes,
                order.ItemsTotal, order.DeliveryFee, order.TotalAmount, items, failureReason);

            await _emailService.SendAsync(smmEmail, failed ? $"Ödəniş uğursuz - sifariş #{shortId} - {order.CustomerName}" : $"Yeni sifariş #{shortId} - {order.CustomerName}", body.BodyHTML);
            emailSent = true;
        }
        catch (Exception ex)
        {
            errorMessage = ex.Message;
            _logger.LogError(ex, "SMM-ə sifariş emaili göndərilə bilmədi. OrderId: {OrderId}", orderId);
        }

        var type = failed ? "OrderFailed" : "NewOrder";
        var title = failed ? $"Ödəniş uğursuz #{shortId}" : $"Yeni sifariş #{shortId}";
        var what = failed
            ? $"{customerName} ({total:0.00} AZN) sifarişinin ödənişi uğursuz oldu ({failureReason})."
            : $"{customerName} ({total:0.00} AZN) sifarişi qəbul olundu.";
        var message = emailSent
            ? $"{what} SMM-ə email göndərildi."
            : $"{what} SMM-ə email GÖNDƏRİLMƏDİ: {errorMessage}";

        var notificationId = Guid.NewGuid();
        try
        {
            _context.Notifications.Add(new Notification
            {
                Id = notificationId,
                Type = type,
                Title = title,
                Message = message.Length > 1000 ? message[..1000] : message,
                OrderId = orderId,
                EmailSent = emailSent,
                Error = errorMessage is { Length: > 1000 } ? errorMessage[..1000] : errorMessage,
                CreatedAt = DateTime.UtcNow
            });
            await _context.SaveChangesAsync(ct);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Bildiriş DB-yə yazıla bilmədi. OrderId: {OrderId}", orderId);
        }

        await PushToAdminAsync(new
        {
            id = notificationId,
            type,
            title,
            message,
            orderId,
            orderNumber = shortId,
            customerName,
            customerPhone,
            recipientPhone,
            items = itemsPayload,
            totalAmount = total,
            emailSent,
            smmEmail,
            error = emailSent ? null : errorMessage,
            sentAt = DateTime.UtcNow
        }, ct);
    }

    private async Task PushToAdminAsync(object payload, CancellationToken ct)
    {
        try
        {
            var baseUrl = _configuration["AdminApi:BaseUrl"];
            var key = _configuration["InternalApi:Key"];

            if (string.IsNullOrWhiteSpace(baseUrl) || string.IsNullOrWhiteSpace(key))
            {
                _logger.LogWarning("AdminApi:BaseUrl və ya InternalApi:Key təyin edilməyib; admin bildirişi göndərilmədi.");
                return;
            }

            using var cts = CancellationTokenSource.CreateLinkedTokenSource(ct);
            cts.CancelAfter(TimeSpan.FromSeconds(10));

            var client = _httpClientFactory.CreateClient();
            using var request = new HttpRequestMessage(
                HttpMethod.Post, $"{baseUrl.TrimEnd('/')}/api/internal/notifications/new-order")
            {
                Content = JsonContent.Create(payload)
            };
            request.Headers.Add("X-Internal-Key", key);

            using var response = await client.SendAsync(request, cts.Token);
            if (!response.IsSuccessStatusCode)
                _logger.LogWarning("Admin API bildirişi rədd etdi: {Status}", (int)response.StatusCode);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Admin API-yə SignalR bildirişi göndərilə bilmədi.");
        }
    }
}

