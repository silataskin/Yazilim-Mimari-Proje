using AkilliKampus.Application.Interfaces;
using AkilliKampus.Domain.Entities;
using AkilliKampus.Domain.Enums;
using AkilliKampus.Domain.Interfaces;

namespace AkilliKampus.Application.Services;

/// <summary>
/// Kampüs duyuru sisteminin merkezi uygulama servisi.
/// Yalnızca Domain arayüzlerine bağımlıdır; Infrastructure detaylarını bilmez.
/// </summary>
public class AnnouncementService : IAnnouncementService
{
  private readonly IUserRepository _userRepository;
  private readonly IAnnouncementRepository _announcementRepository;
  private readonly IAnnouncementFactory _announcementFactory;
  private readonly ISubject _publisher;
  private readonly IObserverRegistrar _observerRegistrar;
  private readonly IAppLogger _logger;

  public AnnouncementService(
    IUserRepository userRepository,
    IAnnouncementRepository announcementRepository,
    IAnnouncementFactory announcementFactory,
    ISubject publisher,
    IObserverRegistrar observerRegistrar,
    IAppLogger logger)
  {
    _userRepository = userRepository;
    _announcementRepository = announcementRepository;
    _announcementFactory = announcementFactory;
    _publisher = publisher;
    _observerRegistrar = observerRegistrar;
    _logger = logger;
  }

  /// <inheritdoc />
  public void AddStudent(string id, string firstName, string lastName)
  {
    AddUser(new Student(id, firstName, lastName));
  }

  /// <inheritdoc />
  public void AddTeacher(string id, string firstName, string lastName)
  {
    AddUser(new Teacher(id, firstName, lastName));
  }

  /// <inheritdoc />
  public void SetNotificationPreferences(string userId, IEnumerable<NotificationChannel> channels)
  {
    var user = _userRepository.GetById(userId);
    if (user is null)
    {
      _logger.Log($"Kullanıcı bulunamadı: {userId}");
      return;
    }

    user.SetNotificationPreferences(channels);
    _logger.Log($"Bildirim tercihleri güncellendi: {user.FullName}");
  }

  /// <inheritdoc />
  public IReadOnlyList<IUser> GetAllUsers() => _userRepository.GetAll();

  /// <inheritdoc />
  public IAnnouncement CreateAnnouncement(AnnouncementType type, string title, string content, DateTime? date = null)
  {
    var announcement = _announcementFactory.Create(type, title, content, date);
    _logger.Log($"Duyuru oluşturuldu: [{type}] {title}");
    return announcement;
  }

  /// <inheritdoc />
  public void PublishAnnouncement(IAnnouncement announcement)
  {
    _announcementRepository.Add(announcement);
    _publisher.Publish(announcement);
    _logger.Log($"Duyuru yayınlandı: {announcement.Title}");
  }

  private void AddUser(IUser user)
  {
    _userRepository.Add(user);
    _observerRegistrar.RegisterUserAsObserver(user);
    _logger.Log($"Kullanıcı sisteme eklendi: {user.FullName} ({user.UserType})");
  }
}
