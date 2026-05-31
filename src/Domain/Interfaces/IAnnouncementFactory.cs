using AkilliKampus.Domain.Enums;

namespace AkilliKampus.Domain.Interfaces;

/// <summary>
/// Factory Pattern - Duyuru nesnelerinin merkezi üretim sözleşmesi.
/// Application Layer bu arayüz üzerinden duyuru oluşturur;
/// somut sınıflar Infrastructure katmanında üretilir.
/// </summary>
public interface IAnnouncementFactory
{
  /// <summary>
  /// Verilen duyuru tipine göre uygun IAnnouncement nesnesini oluşturur.
  /// </summary>
  /// <param name="type">Duyuru tipi (Exam, Event, FoodMenu, Library).</param>
  /// <param name="title">Duyuru başlığı.</param>
  /// <param name="content">Duyuru içeriği.</param>
  /// <param name="date">Yayın tarihi; belirtilmezse anlık zaman kullanılır.</param>
  IAnnouncement Create(AnnouncementType type, string title, string content, DateTime? date = null);
}
