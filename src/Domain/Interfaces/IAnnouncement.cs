using AkilliKampus.Domain.Enums;

namespace AkilliKampus.Domain.Interfaces;

/// <summary>
/// Yayınlanabilir tüm duyurular için temel sözleşme.
/// </summary>
public interface IAnnouncement
{
  string Id { get; }
  string Title { get; }
  string Content { get; }
  DateTime Date { get; }
  AnnouncementType Type { get; }
}
