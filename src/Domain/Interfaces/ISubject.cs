namespace AkilliKampus.Domain.Interfaces;

/// <summary>
/// Observer Pattern - Konu (Subject) arayüzü.
/// Duyuruları yönetir ve kayıtlı gözlemcilere bildirim gönderir.
/// </summary>
public interface ISubject
{
  /// <summary>Gözlemci listesine yeni bir abone ekler.</summary>
  void Attach(IObserver observer);

  /// <summary>Gözlemci listesinden aboneliği kaldırır.</summary>
  void Detach(IObserver observer);

  /// <summary>
  /// Yeni duyuruyu yayınlar ve kayıtlı tüm gözlemcilere iletir.
  /// </summary>
  void Publish(IAnnouncement announcement);
}
