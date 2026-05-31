using AkilliKampus.Domain.Enums;

namespace AkilliKampus.Domain.Entities.Announcements;

/// <summary>
/// Sınav tarihi değişikliği, sınav yeri veya sınav duyurularını temsil eder.
/// Öğrenci ve öğretmenler bu tür duyurulardan doğrudan etkilenir.
/// </summary>
public class ExamAnnouncement : Announcement
{
  /// <inheritdoc />
  public override AnnouncementType Type => AnnouncementType.Exam;

  /// <summary>Yeni bir sınav duyurusu oluşturur.</summary>
  public ExamAnnouncement(string title, string content, DateTime? date = null)
    : base(title, content, date)
  {
  }
}
