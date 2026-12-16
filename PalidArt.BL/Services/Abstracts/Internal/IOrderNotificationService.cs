namespace PalidArt.BL.Services.Abstracts.Internal;

public interface IOrderNotificationService
{
    /// <summary>
    /// Yeni sifariş haqqında email göndərir və nəticəni admin panelə (SignalR) bildirir.
    /// Heç vaxt exception atmır: bildiriş xətası sifarişi pozmamalıdır.
    /// </summary>
    Task NotifyNewOrderAsync(Guid orderId, CancellationToken ct = default);
}
