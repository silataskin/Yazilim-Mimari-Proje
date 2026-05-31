using AkilliKampus.Domain.Interfaces;

namespace AkilliKampus.Infrastructure.Data;

/// <summary>
/// Basit bellek içi kullanıcı deposu.
/// Kalıcı veritabanı yerine uygulama çalışma süresince veri tutar.
/// </summary>
public class InMemoryUserRepository : IUserRepository
{
  private readonly List<IUser> _users = [];

  /// <inheritdoc />
  public void Add(IUser user)
  {
    _users.Add(user);
  }

  /// <inheritdoc />
  public IUser? GetById(string id)
  {
    return _users.FirstOrDefault(u => u.Id == id);
  }

  /// <inheritdoc />
  public IReadOnlyList<IUser> GetAll()
  {
    return _users.AsReadOnly();
  }
}
