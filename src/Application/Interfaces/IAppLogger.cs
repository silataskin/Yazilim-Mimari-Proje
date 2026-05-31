namespace AkilliKampus.Application.Interfaces;

/// <summary>
/// Uygulama genelinde loglama sözleşmesi.
/// Application Layer somut Logger sınıfını bilmez; Infrastructure uygular.
/// </summary>
public interface IAppLogger
{
  void Log(string message);
}
