using AkilliKampus.Domain.Enums;

namespace AkilliKampus.Domain.Interfaces;

/// <summary>
/// Factory Pattern - Bildirim nesnelerinin merkezi üretim sözleşmesi.
/// </summary>
public interface INotificationFactory
{
  /// <summary>
  /// Verilen bildirim tipine göre uygun INotification nesnesini oluşturur.
  /// </summary>
  INotification Create(NotificationChannel channel, string recipientName, string message);
}
