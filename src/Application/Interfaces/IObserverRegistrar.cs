using AkilliKampus.Domain.Interfaces;

namespace AkilliKampus.Application.Interfaces;

/// <summary>
/// Kullanıcıları duyuru yayıncısına (Subject) gözlemci olarak kaydeder.
/// Somut Observer sınıfları Infrastructure katmanında oluşturulur.
/// </summary>
public interface IObserverRegistrar
{
  void RegisterUserAsObserver(IUser user);
}
