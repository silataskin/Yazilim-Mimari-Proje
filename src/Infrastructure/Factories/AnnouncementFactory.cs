using AkilliKampus.Domain.Entities.Announcements;
using AkilliKampus.Domain.Enums;
using AkilliKampus.Domain.Interfaces;

namespace AkilliKampus.Infrastructure.Factories;

/// <summary>
/// Factory Pattern - Duyuru nesnelerinin merkezi üreticisi.
/// AnnouncementType değerine göre uygun somut duyuru sınıfını oluşturur.
/// </summary>
public class AnnouncementFactory : IAnnouncementFactory
{
  /// <inheritdoc />
  public IAnnouncement Create(AnnouncementType type, string title, string content, DateTime? date = null)
  {
    return type switch
    {
      AnnouncementType.Exam => new ExamAnnouncement(title, content, date),
      AnnouncementType.Event => new EventAnnouncement(title, content, date),
      AnnouncementType.FoodMenu => new FoodMenuAnnouncement(title, content, date),
      AnnouncementType.Library => new LibraryAnnouncement(title, content, date),
      _ => throw new ArgumentOutOfRangeException(nameof(type), type, "Bilinmeyen duyuru tipi.")
    };
  }
}

/*
 * Factory Pattern Neden Kullanıldı?
 * ---------------------------------
 * Kampüste sınav, etkinlik, yemekhane ve kütüphane gibi farklı duyuru
 * türleri bulunur. Her türün kendine özgü bir sınıfı vardır (ExamAnnouncement,
 * EventAnnouncement vb.). AnnouncementFactory, duyuru tipine göre doğru nesneyi
 * oluşturma sorumluluğunu tek noktada toplar. Application Layer'daki
 * AnnouncementService yalnızca IAnnouncementFactory arayüzünü kullanır;
 * somut sınıf adlarını bilmez. Yeni bir duyuru tipi eklemek yalnızca enum'a
 * yeni değer ve fabrikaya yeni bir case eklemeyi gerektirir.
 */
