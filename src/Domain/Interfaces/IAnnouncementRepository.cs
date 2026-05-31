namespace AkilliKampus.Domain.Interfaces;

/// <summary>
/// Duyuru verilerinin kalıcılığı için sözleşme.
/// </summary>
public interface IAnnouncementRepository
{
  void Add(IAnnouncement announcement);
  IReadOnlyList<IAnnouncement> GetAll();
}
