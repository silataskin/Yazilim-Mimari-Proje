using AkilliKampus.Application.Interfaces;
using AkilliKampus.Domain.Interfaces;

namespace AkilliKampus.Infrastructure.Observers;

/// <summary>
/// Observer Pattern - Konu (Subject) sınıfı.
/// Yeni duyuru yayınlandığında kayıtlı tüm gözlemcilere haber verir.
/// </summary>
public class AnnouncementPublisher : ISubject
{
  private readonly List<IObserver> _observers = [];
  private readonly IAppLogger _logger;

  public AnnouncementPublisher(IAppLogger logger)
  {
    _logger = logger;
  }

  /// <inheritdoc />
  public void Attach(IObserver observer)
  {
    if (!_observers.Contains(observer))
    {
      _observers.Add(observer);
      _logger.Log($"Gözlemci eklendi: {observer.User.FullName} ({observer.User.UserType})");
    }
  }

  /// <inheritdoc />
  public void Detach(IObserver observer)
  {
    if (_observers.Remove(observer))
    {
      _logger.Log($"Gözlemci kaldırıldı: {observer.User.FullName}");
    }
  }

  /// <inheritdoc />
  public void Publish(IAnnouncement announcement)
  {
    foreach (var observer in _observers)
    {
      observer.Update(announcement);
    }
  }
}

/*
 * Observer Pattern Neden Kullanıldı?
 * ---------------------------------
 * Yeni duyuru yayınlandığında birden fazla kullanıcı tipi aynı anda
 * bilgilendirilmelidir. AnnouncementPublisher duyuruyu bir kez yayınlar;
 * StudentObserver ve TeacherObserver kendi bildirim davranışlarını uygular.
 */
