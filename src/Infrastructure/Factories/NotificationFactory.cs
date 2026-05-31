using AkilliKampus.Domain.Enums;
using AkilliKampus.Domain.Interfaces;
using AkilliKampus.Infrastructure.Notifications;

namespace AkilliKampus.Infrastructure.Factories;

/// <summary>
/// Factory Pattern - Bildirim nesnelerinin merkezi üreticisi.
/// Verilen bildirim tipine göre doğru notification sınıfını oluşturur.
/// </summary>
public class NotificationFactory : INotificationFactory
{
  /// <summary>
  /// Bildirim kanalına (tipine) göre uygun INotification nesnesini üretir.
  /// </summary>
  /// <param name="channel">Bildirim tipi: Email, Sms veya Push.</param>
  /// <param name="recipientName">Alıcının adı.</param>
  /// <param name="message">Gönderilecek mesaj.</param>
  /// <returns>İlgili kanala ait bildirim nesnesi.</returns>
  public INotification Create(NotificationChannel channel, string recipientName, string message)
  {
    return channel switch
    {
      NotificationChannel.Email => new EmailNotification(recipientName, message),
      NotificationChannel.Sms => new SmsNotification(recipientName, message),
      NotificationChannel.Push => new PushNotification(recipientName, message),
      _ => throw new ArgumentOutOfRangeException(nameof(channel), channel, "Bilinmeyen bildirim tipi.")
    };
  }
}

/*
 * Factory Pattern Neden Kullanıldı?
 * ---------------------------------
 * Sistemde e-posta, SMS ve mobil olmak üzere birden fazla bildirim kanalı vardır.
 * Her kanalın kendine özgü bir sınıfı (EmailNotification, SmsNotification,
 * PushNotification) bulunur. NotificationFactory, hangi kanalın kullanılacağına
 * karar vererek doğru nesneyi oluşturma sorumluluğunu tek noktada toplar.
 * Böylece NotificationService veya Observer sınıfları somut sınıf adlarını
 * bilmeden INotification arayüzü üzerinden çalışabilir; yeni bir kanal
 * eklemek yalnızca fabrikaya yeni bir case eklemeyi gerektirir.
 */
