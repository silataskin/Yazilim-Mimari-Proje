using AkilliKampus.Application.Interfaces;
using AkilliKampus.Domain.Enums;
using AkilliKampus.Domain.Interfaces;

namespace AkilliKampus.Infrastructure.Observers;

/// <summary>
/// Observer Pattern - Öğrenci gözlemcisi.
/// </summary>
public class StudentObserver : ObserverBase
{
  public StudentObserver(IUser user, INotificationService notificationService, IAppLogger logger)
    : base(ValidateStudent(user), notificationService, logger)
  {
  }

  protected override bool IsRelevant(AnnouncementType type) =>
    type is AnnouncementType.Exam or AnnouncementType.Event or AnnouncementType.FoodMenu;

  protected override string FormatMessage(IAnnouncement announcement) =>
    $"[Öğrenci] {announcement.Title}: {announcement.Content}";

  protected override string GetReceivedLogMessage(IAnnouncement announcement) =>
    $"Öğrenci '{User.FullName}' duyuru aldı: {announcement.Title} ({announcement.Date:dd.MM.yyyy})";

  private static IUser ValidateStudent(IUser user)
  {
    if (user.UserType != UserType.Student)
    {
      throw new ArgumentException("StudentObserver yalnızca öğrenci kullanıcılar için oluşturulabilir.", nameof(user));
    }

    return user;
  }
}
