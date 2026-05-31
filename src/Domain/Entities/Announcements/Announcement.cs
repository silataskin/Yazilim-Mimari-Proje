using AkilliKampus.Domain.Enums;
using AkilliKampus.Domain.Interfaces;

namespace AkilliKampus.Domain.Entities.Announcements;

/// <summary>
/// Kampüste yayınlanan tüm duyuru tipleri için soyut temel sınıf.
/// Başlık, içerik ve tarih gibi ortak alanlar burada tutulur;
/// her alt sınıf kendi duyuru türünü tanımlar.
/// </summary>
public abstract class Announcement : IAnnouncement
{
  /// <summary>Benzersiz duyuru kimliği.</summary>
  public string Id { get; protected set; } = Guid.NewGuid().ToString();

  /// <summary>Duyurunun kısa başlığı.</summary>
  public string Title { get; protected set; } = string.Empty;

  /// <summary>Duyurunun detaylı içeriği.</summary>
  public string Content { get; protected set; } = string.Empty;

  /// <summary>Duyurunun oluşturulma / yayınlanma tarihi.</summary>
  public DateTime Date { get; protected set; }

  /// <summary>Duyurunun ait olduğu kategori (sınav, etkinlik vb.).</summary>
  public abstract AnnouncementType Type { get; }

  /// <summary>
  /// Ortak alanları başlatan korumalı yapıcı.
  /// Tarih belirtilmezse anlık zaman kullanılır.
  /// </summary>
  protected Announcement(string title, string content, DateTime? date = null)
  {
    Title = title;
    Content = content;
    Date = date ?? DateTime.Now;
  }
}
