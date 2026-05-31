namespace AkilliKampus.Domain.Enums;

/// <summary>
/// Bildirim kanallarını tanımlar.
/// Gerçek e-posta/SMS servisi zorunlu değil; konsol çıktısı yeterlidir.
/// </summary>
public enum NotificationChannel
{
  Email,
  Sms,
  Push
}
