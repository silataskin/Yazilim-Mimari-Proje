using AkilliKampus.Application.Interfaces;
using AkilliKampus.Domain.Enums;
using AkilliKampus.Domain.Interfaces;

namespace AkilliKampus.Infrastructure.Observers;

/// <summary>
/// Observer sınıfları için ortak bildirim ve loglama davranışı.
/// </summary>
public abstract class ObserverBase : IObserver
{
  protected readonly INotificationService NotificationService;
  protected readonly IAppLogger Logger;

  /// <inheritdoc />
  public IUser User { get; }

  protected ObserverBase(IUser user, INotificationService notificationService, IAppLogger logger)
  {
    User = user;
    NotificationService = notificationService;
    Logger = logger;
  }

  /// <inheritdoc />
  public void Update(IAnnouncement announcement)
  {
    if (!IsRelevant(announcement.Type))
    {
      return;
    }

    var message = FormatMessage(announcement);
    SendViaPreferredChannels(message);
    Logger.Log(GetReceivedLogMessage(announcement));
  }

  protected abstract bool IsRelevant(AnnouncementType type);
  protected abstract string FormatMessage(IAnnouncement announcement);
  protected abstract string GetReceivedLogMessage(IAnnouncement announcement);

  private void SendViaPreferredChannels(string message)
  {
    if (User.NotificationPreferences.Count == 0)
    {
      Logger.Log($"'{User.FullName}' için bildirim tercihi tanımlı değil; bildirim atlandı.");
      return;
    }

    foreach (var channel in User.NotificationPreferences)
    {
      NotificationService.SendNotification(User, message, channel);
    }
  }
}
