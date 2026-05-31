using AkilliKampus.Domain.Enums;

namespace AkilliKampus.Domain.Entities.Announcements;

/// <summary>
/// Seminer, konferans ve kampüs etkinlik duyurularını temsil eder.
/// Geniş kitleye yönelik bilgilendirme amaçlı kullanılır.
/// </summary>
public class EventAnnouncement : Announcement
{
  /// <inheritdoc />
  public override AnnouncementType Type => AnnouncementType.Event;

  /// <summary>Yeni bir etkinlik duyurusu oluşturur.</summary>
  public EventAnnouncement(string title, string content, DateTime? date = null)
    : base(title, content, date)
  {
  }
}
