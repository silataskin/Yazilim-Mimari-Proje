using AkilliKampus.Domain.Enums;

namespace AkilliKampus.Domain.Entities.Announcements;

/// <summary>
/// Yemekhane günlük menü ve yemek duyurularını temsil eder.
/// Öğrencilerin günlük yemek bilgisine erişmesini sağlar.
/// </summary>
public class FoodMenuAnnouncement : Announcement
{
  /// <inheritdoc />
  public override AnnouncementType Type => AnnouncementType.FoodMenu;

  /// <summary>Yeni bir yemekhane menü duyurusu oluşturur.</summary>
  public FoodMenuAnnouncement(string title, string content, DateTime? date = null)
    : base(title, content, date)
  {
  }
}
