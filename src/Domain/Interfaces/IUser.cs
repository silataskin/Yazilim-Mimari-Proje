using AkilliKampus.Domain.Enums;

namespace AkilliKampus.Domain.Interfaces;

/// <summary>
/// Tüm kampüs kullanıcıları için ortak sözleşme.
/// Öğrenci ve öğretmen bu arayüzü uygular.
/// </summary>
public interface IUser
{
  string Id { get; }
  string FirstName { get; }
  string LastName { get; }
  string FullName { get; }
  UserType UserType { get; }

  /// <summary>Kullanıcının tercih ettiği bildirim kanalları.</summary>
  IReadOnlyList<NotificationChannel> NotificationPreferences { get; }

  /// <summary>Bildirim kanalı tercihlerini günceller.</summary>
  void SetNotificationPreferences(IEnumerable<NotificationChannel> channels);
}
