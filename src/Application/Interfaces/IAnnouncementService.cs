using AkilliKampus.Domain.Enums;
using AkilliKampus.Domain.Interfaces;

namespace AkilliKampus.Application.Interfaces;

/// <summary>
/// Kampüs duyuru sisteminin ana uygulama servisi.
/// </summary>
public interface IAnnouncementService
{
  void AddStudent(string id, string firstName, string lastName);
  void AddTeacher(string id, string firstName, string lastName);
  void SetNotificationPreferences(string userId, IEnumerable<NotificationChannel> channels);
  IReadOnlyList<IUser> GetAllUsers();
  IAnnouncement CreateAnnouncement(AnnouncementType type, string title, string content, DateTime? date = null);
  void PublishAnnouncement(IAnnouncement announcement);
}
