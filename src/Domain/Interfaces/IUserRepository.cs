namespace AkilliKampus.Domain.Interfaces;

/// <summary>
/// Kullanıcı verilerinin kalıcılığı için sözleşme (basit veri yönetimi).
/// </summary>
public interface IUserRepository
{
  void Add(IUser user);
  IUser? GetById(string id);
  IReadOnlyList<IUser> GetAll();
}
