using AkilliKampus.Domain.Enums;

namespace AkilliKampus.Domain.Entities.Announcements;

/// <summary>
/// Kütüphane çalışma saati, kapalı gün ve hizmet güncellemelerini temsil eder.
/// Kütüphane kullanıcılarını bilgilendirmek için kullanılır.
/// </summary>
public class LibraryAnnouncement : Announcement
{
  /// <inheritdoc />
  public override AnnouncementType Type => AnnouncementType.Library;

  /// <summary>Yeni bir kütüphane duyurusu oluşturur.</summary>
  public LibraryAnnouncement(string title, string content, DateTime? date = null)
    : base(title, content, date)
  {
  }
}
