using AkilliKampus.Domain.Interfaces;

namespace AkilliKampus.Infrastructure.Data;

/// <summary>
/// Basit bellek içi duyuru deposu.
/// </summary>
public class InMemoryAnnouncementRepository : IAnnouncementRepository
{
  private readonly List<IAnnouncement> _announcements = [];

  /// <inheritdoc />
  public void Add(IAnnouncement announcement)
  {
    _announcements.Add(announcement);
  }

  /// <inheritdoc />
  public IReadOnlyList<IAnnouncement> GetAll()
  {
    return _announcements.AsReadOnly();
  }
}
