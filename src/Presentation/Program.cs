namespace AkilliKampus.Presentation;

/// <summary>
/// Presentation Layer - Uygulama giriş noktası.
/// Demo senaryosu PDF gereksinimlerindeki örnek akışı çalıştırır.
/// </summary>
internal static class Program
{
  private static void Main()
  {
    var announcementService = CompositionRoot.CreateAnnouncementService();

    DemoScenario.Run(announcementService);

    Console.WriteLine();
    if (!Console.IsInputRedirected)
    {
      Console.WriteLine("Çıkmak için bir tuşa basın...");
      Console.ReadKey();
    }
  }
}
