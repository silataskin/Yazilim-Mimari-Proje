using AkilliKampus.Application.Interfaces;
using AkilliKampus.Domain.Enums;
using AkilliKampus.Domain.Interfaces;

namespace AkilliKampus.Infrastructure.Observers;

/// <summary>
/// Observer Pattern - Öğretmen gözlemcisi.
/// </summary>
public class TeacherObserver : ObserverBase
{
  public TeacherObserver(IUser user, INotificationService notificationService, IAppLogger logger)
    : base(ValidateTeacher(user), notificationService, logger)
  {
  }

  protected override bool IsRelevant(AnnouncementType type) =>
    type is AnnouncementType.Exam or AnnouncementType.Event or AnnouncementType.Library;

  protected override string FormatMessage(IAnnouncement announcement) =>
    $"[Öğretmen] {announcement.Title}: {announcement.Content}";

  protected override string GetReceivedLogMessage(IAnnouncement announcement) =>
    $"Öğretmen '{User.FullName}' duyuru aldı: {announcement.Title} ({announcement.Date:dd.MM.yyyy})";

  private static IUser ValidateTeacher(IUser user)
  {
    if (user.UserType != UserType.Teacher)
    {
      throw new ArgumentException("TeacherObserver yalnızca öğretmen kullanıcılar için oluşturulabilir.", nameof(user));
    }

    return user;
  }
}
