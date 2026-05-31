using AkilliKampus.Domain.Enums;
using AkilliKampus.Domain.Interfaces;

namespace AkilliKampus.Infrastructure.Notifications;

/// <summary>
/// SMS bildirim kanalını temsil eder.
/// Gerçek SMS servisi kullanılmaz; konsola simülasyon çıktısı verilir.
/// </summary>
public class SmsNotification : INotification
{
  public string RecipientName { get; }
  public string Message { get; }
  public NotificationChannel Channel => NotificationChannel.Sms;

  public SmsNotification(string recipientName, string message)
  {
    RecipientName = recipientName;
    Message = message;
  }

  /// <inheritdoc />
  public void Send()
  {
    Console.WriteLine($"SMS bildirimi gönderildi... Alıcı: {RecipientName} | Mesaj: {Message}");
  }
}
