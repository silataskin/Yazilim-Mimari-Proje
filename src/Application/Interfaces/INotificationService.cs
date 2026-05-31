using AkilliKampus.Domain.Enums;
using AkilliKampus.Domain.Interfaces;

namespace AkilliKampus.Application.Interfaces;

/// <summary>
/// Bildirim gönderimi için uygulama katmanı sözleşmesi.
/// </summary>
public interface INotificationService
{
  void SendNotification(IUser user, string message, NotificationChannel channel);
}
