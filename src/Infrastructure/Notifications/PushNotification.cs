using AkilliKampus.Domain.Enums;
using AkilliKampus.Domain.Interfaces;

namespace AkilliKampus.Infrastructure.Notifications;

/// <summary>
/// Mobil (push) bildirim kanalını temsil eder.
/// Gerçek push servisi kullanılmaz; konsola simülasyon çıktısı verilir.
/// </summary>
public class PushNotification : INotification
{
  public string RecipientName { get; }
  public string Message { get; }
  public NotificationChannel Channel => NotificationChannel.Push;

  public PushNotification(string recipientName, string message)
  {
    RecipientName = recipientName;
    Message = message;
  }

  /// <inheritdoc />
  public void Send()
  {
    Console.WriteLine($"Mobil bildirim gönderildi... Alıcı: {RecipientName} | Mesaj: {Message}");
  }
}
