using AkilliKampus.Application.Interfaces;
using AkilliKampus.Application.Services;
using AkilliKampus.Domain.Interfaces;
using AkilliKampus.Infrastructure.Data;
using AkilliKampus.Infrastructure.Factories;
using AkilliKampus.Infrastructure.Observers;
using AkilliKampus.Infrastructure.Singletons;

namespace AkilliKampus.Presentation;

/// <summary>
/// Composition Root - Somut sınıflar burada oluşturulup arayüzlere atanır.
/// </summary>
public static class CompositionRoot
{
  public static IAnnouncementService CreateAnnouncementService()
  {
    IAppLogger logger = Logger.Instance;

    IUserRepository userRepository = new InMemoryUserRepository();
    IAnnouncementRepository announcementRepository = new InMemoryAnnouncementRepository();
    IAnnouncementFactory announcementFactory = new AnnouncementFactory();
    INotificationFactory notificationFactory = new NotificationFactory();
    ISubject publisher = new AnnouncementPublisher(logger);

    INotificationService notificationService = new NotificationService(notificationFactory);
    IObserverRegistrar observerRegistrar = new ObserverRegistrar(publisher, notificationService, logger);

    return new AnnouncementService(
      userRepository,
      announcementRepository,
      announcementFactory,
      publisher,
      observerRegistrar,
      logger);
  }
}
