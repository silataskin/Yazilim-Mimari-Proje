using AkilliKampus.Domain.Enums;

namespace AkilliKampus.Domain.Interfaces;

/// <summary>
/// Tüm bildirim kanalları için ortak sözleşme.
/// E-posta, SMS ve mobil bildirim bu arayüzü uygular.
/// </summary>
public interface INotification
{
  /// <summary>Bildirimin gönderileceği kişinin adı.</summary>
  string RecipientName { get; }

  /// <summary>Bildirim içeriği.</summary>
  string Message { get; }

  /// <summary>Bildirimin gönderildiği kanal (e-posta, SMS, mobil).</summary>
  NotificationChannel Channel { get; }

  /// <summary>
  /// Bildirimi ilgili kanala gönderir.
  /// Gerçek servis yerine konsola simülasyon çıktısı verilir.
  /// </summary>
  void Send();
}
