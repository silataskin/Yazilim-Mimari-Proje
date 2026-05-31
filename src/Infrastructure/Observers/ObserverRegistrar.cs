using AkilliKampus.Application.Interfaces;
using AkilliKampus.Domain.Enums;
using AkilliKampus.Domain.Interfaces;

namespace AkilliKampus.Infrastructure.Observers;

/// <summary>
/// Kullanıcı tipine göre uygun Observer nesnesini oluşturur ve Subject'e kaydeder.
/// </summary>
public class ObserverRegistrar : IObserverRegistrar
{
  private readonly ISubject _subject;
  private readonly INotificationService _notificationService;
  private readonly IAppLogger _logger;

  public ObserverRegistrar(
    ISubject subject,
    INotificationService notificationService,
    IAppLogger logger)
  {
    _subject = subject;
    _notificationService = notificationService;
    _logger = logger;
  }

  /// <inheritdoc />
  public void RegisterUserAsObserver(IUser user)
  {
    IObserver observer = user.UserType switch
    {
      UserType.Student => new StudentObserver(user, _notificationService, _logger),
      UserType.Teacher => new TeacherObserver(user, _notificationService, _logger),
      _ => throw new ArgumentOutOfRangeException(nameof(user), user.UserType, "Bilinmeyen kullanıcı tipi.")
    };

    _subject.Attach(observer);
  }
}
