namespace PalidArt.BL.Services.Abstracts.Internal;

public interface IOrderNotificationService
{
    /// <summary>
    /// Yeni (ödənilmiş) sifariş haqqında SMM-ə email göndərir və nəticəni admin panelə (SignalR) bildirir.
    /// Heç vaxt exception atmır: bildiriş xətası ödəniş axınını pozmamalıdır.
    /// </summary>
    Task NotifyNewOrderAsync(Guid orderId, CancellationToken ct = default);

    /// <summary>Ödəniş uğursuz olduqda eyni qaydada SMM-ə email və admin panelə bildiriş göndərir.</summary>
    Task NotifyOrderFailedAsync(Guid orderId, string reason, CancellationToken ct = default);
}

