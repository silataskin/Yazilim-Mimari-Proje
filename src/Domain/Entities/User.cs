using AkilliKampus.Domain.Enums;
using AkilliKampus.Domain.Interfaces;

namespace AkilliKampus.Domain.Entities;

/// <summary>
/// Kampüs sistemindeki tüm kullanıcı tipleri için soyut temel sınıf.
/// Ortak alanlar (ad, soyad, bildirim tercihleri) burada tanımlanır;
/// alt sınıflar kendi kullanıcı tipini belirler.
/// </summary>
public abstract class User : IUser
{
  /// <summary>Benzersiz kullanıcı kimliği.</summary>
  public string Id { get; protected set; } = string.Empty;

  /// <summary>Kullanıcının adı.</summary>
  public string FirstName { get; protected set; } = string.Empty;

  /// <summary>Kullanıcının soyadı.</summary>
  public string LastName { get; protected set; } = string.Empty;

  /// <summary>Ad ve soyadın birleşiminden oluşan tam isim.</summary>
  public string FullName => $"{FirstName} {LastName}".Trim();

  /// <summary>Kullanıcının sistemdeki rolü (Öğrenci / Öğretmen).</summary>
  public abstract UserType UserType { get; }

  /// <summary>
  /// Kullanıcının bildirim almak istediği kanallar listesi.
  /// Örneğin: e-posta, SMS veya mobil bildirim.
  /// </summary>
  public List<NotificationChannel> NotificationPreferences { get; protected set; } = [];

  IReadOnlyList<NotificationChannel> IUser.NotificationPreferences => NotificationPreferences;

  /// <summary>
  /// Kullanıcının bildirim tercihlerini günceller.
  /// Mevcut tercihler silinir ve verilen kanallar atanır.
  /// </summary>
  public void SetNotificationPreferences(IEnumerable<NotificationChannel> channels)
  {
    NotificationPreferences.Clear();
    NotificationPreferences.AddRange(channels);
  }

  /// <summary>Belirtilen bildirim kanalını tercihlere ekler.</summary>
  public void AddNotificationPreference(NotificationChannel channel)
  {
    if (!NotificationPreferences.Contains(channel))
    {
      NotificationPreferences.Add(channel);
    }
  }

  /// <summary>Belirtilen bildirim kanalını tercihlerden kaldırır.</summary>
  public void RemoveNotificationPreference(NotificationChannel channel)
  {
    NotificationPreferences.Remove(channel);
  }
}
