namespace AkilliKampus.Domain.Interfaces;

/// <summary>
/// Observer Pattern - Gözlemci (Observer) arayüzü.
/// Duyuru konusuna (Subject) abone olan tüm gözlemciler bu sözleşmeyi uygular.
/// </summary>
public interface IObserver
{
  /// <summary>Abone olan kullanıcıyı temsil eder.</summary>
  IUser User { get; }

  /// <summary>
  /// Konu yeni bir duyuru yayınladığında çağrılır.
  /// Her gözlemci kendi kullanıcı tipine göre tepki verir.
  /// </summary>
  void Update(IAnnouncement announcement);
}
