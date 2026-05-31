namespace AkilliKampus.Domain.Enums;

/// <summary>
/// Kampüste yayınlanabilecek duyuru türlerini tanımlar.
/// AnnouncementFactory, bu enum değerine göre uygun duyuru nesnesini üretir.
/// </summary>
public enum AnnouncementType
{
  /// <summary>Sınav tarihi, yeri veya sınav duyuruları.</summary>
  Exam,

  /// <summary>Seminer, konferans ve kampüs etkinlik duyuruları.</summary>
  Event,

  /// <summary>Yemekhane menü ve yemek duyuruları.</summary>
  FoodMenu,

  /// <summary>Kütüphane çalışma saati ve hizmet duyuruları.</summary>
  Library
}
