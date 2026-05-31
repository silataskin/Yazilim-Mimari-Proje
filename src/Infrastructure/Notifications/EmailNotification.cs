using AkilliKampus.Domain.Enums;
using AkilliKampus.Domain.Interfaces;

namespace AkilliKampus.Infrastructure.Notifications;

/// <summary>
/// E-posta bildirim kanalını temsil eder.
/// Gerçek e-posta servisi kullanılmaz; konsola simülasyon çıktısı verilir.
/// </summary>
public class EmailNotification : INotification
{
  public string RecipientName { get; }
  public string Message { get; }
  public NotificationChannel Channel => NotificationChannel.Email;

  public EmailNotification(string recipientName, string message)
  {
    RecipientName = recipientName;
    Message = message;
  }

  /// <inheritdoc />
  public void Send()
  {
    Console.WriteLine($"E-posta bildirimi gönderildi... Alıcı: {RecipientName} | Mesaj: {Message}");
  }
}
