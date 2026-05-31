using AkilliKampus.Application.Interfaces;

namespace AkilliKampus.Infrastructure.Singletons;

/// <summary>
/// Singleton Pattern - Sistem genelinde tek bir loglama örneği sağlar.
/// IAppLogger arayüzünü uygulayarak Application Layer'a sunulur.
/// </summary>
public sealed class Logger : IAppLogger
{
  private static Logger? _instance;
  private static readonly object Lock = new();

  private Logger()
  {
  }

  public static Logger Instance
  {
    get
    {
      if (_instance is null)
      {
        lock (Lock)
        {
          _instance ??= new Logger();
        }
      }

      return _instance;
    }
  }

  /// <inheritdoc />
  public void Log(string message)
  {
    Console.WriteLine($"[LOG] {message}");
  }
}

/*
 * Singleton Pattern Neden Logger İçin Uygun?
 * ------------------------------------------
 * Logger, uygulama genelinde log kayıtlarını tek bir noktadan yönetmelidir.
 * Birden fazla Logger örneği oluşturulması hem gereksiz kaynak tüketimine
 * yol açar hem de log çıktılarının dağınık ve tutarsız olmasına neden olur.
 * Singleton sayesinde tüm sınıflar Logger.Instance üzerinden aynı nesneye erişir;
 * loglama davranışı merkezi ve tutarlı kalır.
 */
