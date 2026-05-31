using AkilliKampus.Application.Interfaces;
using AkilliKampus.Domain.Enums;
using AkilliKampus.Domain.Interfaces;

namespace AkilliKampus.Application.Services;

/// <summary>
/// Bildirim gönderim işlemlerini koordine eder.
/// NotificationFactory aracılığıyla uygun kanal nesnesini üretir.
/// </summary>
public class NotificationService : INotificationService
{
  private readonly INotificationFactory _notificationFactory;

  public NotificationService(INotificationFactory notificationFactory)
  {
    _notificationFactory = notificationFactory;
  }

  /// <inheritdoc />
  public void SendNotification(IUser user, string message, NotificationChannel channel)
  {
    var notification = _notificationFactory.Create(channel, user.FullName, message);
    notification.Send();
  }
}
