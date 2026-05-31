using AkilliKampus.Application.Interfaces;
using AkilliKampus.Domain.Enums;

namespace AkilliKampus.Presentation;

/// <summary>
/// PDF gereksinimlerindeki örnek senaryoyu çalıştırır.
/// </summary>
public static class DemoScenario
{
  public static void Run(IAnnouncementService service)
  {
    PrintBanner();

    WriteStep(1, "Kullanıcılar sisteme ekleniyor...");

    service.AddStudent("S001", "Sıla", "Taşkın");
    service.AddStudent("S002", "Simel", "Yüksel");
    service.AddTeacher("T001", "Deniz", "Kılınç");

    Console.WriteLine();
    Console.WriteLine("  ✓ 2 öğrenci ve 1 öğretmen kaydedildi.");
    Console.WriteLine("  ✓ Her kullanıcı Observer Pattern ile AnnouncementPublisher'a abone edildi.");
    Console.WriteLine();

    WriteStep(2, "Kullanıcı bildirim tercihleri ayarlanıyor...");

    service.SetNotificationPreferences("S001", [NotificationChannel.Email, NotificationChannel.Push]);
    service.SetNotificationPreferences("S002", [NotificationChannel.Sms]);
    service.SetNotificationPreferences("T001", [NotificationChannel.Email, NotificationChannel.Sms]);

    Console.WriteLine();
    Console.WriteLine("  ✓ Sıla Taşkın    → E-posta, Push");
    Console.WriteLine("  ✓ Simel Yüksel   → SMS");
    Console.WriteLine("  ✓ Deniz Kılınç   → E-posta, SMS");
    Console.WriteLine();

    WriteStep(3, "Yönetici yeni bir sınav duyurusu oluşturuyor...");
    Console.WriteLine();
    Console.WriteLine("  → AnnouncementFactory devreye giriyor (Factory Pattern)...");

    var examAnnouncement = service.CreateAnnouncement(
      AnnouncementType.Exam,
      "BIL3204 Final Sınavı",
      "Final sınavı 15 Haziran 2026 Cumartesi günü saat 10:00'da A-101 nolu salonda yapılacaktır.",
      new DateTime(2026, 6, 15));

    Console.WriteLine($"  ✓ ExamAnnouncement nesnesi üretildi → {examAnnouncement.GetType().Name}");
    Console.WriteLine();

    WriteStep(4, "Duyuru yayınlanıyor...");
    Console.WriteLine();
    Console.WriteLine("  → AnnouncementPublisher duyuruyu abonelere iletiyor (Observer Pattern)...");
    Console.WriteLine("  → NotificationFactory bildirim kanallarını üretiyor (Factory Pattern)...");
    Console.WriteLine();

    service.PublishAnnouncement(examAnnouncement);

    Console.WriteLine();
    WriteStep(5, "Senaryo tamamlandı!");
    Console.WriteLine();
    PrintSummary();
  }

  private static void PrintBanner()
  {
    Console.WriteLine();
    Console.WriteLine("╔══════════════════════════════════════════════════════════╗");
    Console.WriteLine("║   AKILLI KAMPÜS DUYURU VE BİLDİRİM YÖNETİM SİSTEMİ      ║");
    Console.WriteLine("║              Demo Senaryo - Final Projesi                ║");
    Console.WriteLine("╚══════════════════════════════════════════════════════════╝");
    Console.WriteLine();
  }

  private static void WriteStep(int step, string description) =>
    Console.WriteLine($"── ADIM {step} ── {description}");

  private static void PrintSummary()
  {
    Console.WriteLine("  Kullanılan Tasarım Desenleri:");
    Console.WriteLine("  ┌─────────────────┬────────────────────────────────────────────┐");
    Console.WriteLine("  │ Observer        │ AnnouncementPublisher, StudentObserver,     │");
    Console.WriteLine("  │                 │ TeacherObserver                             │");
    Console.WriteLine("  ├─────────────────┼────────────────────────────────────────────┤");
    Console.WriteLine("  │ Factory         │ AnnouncementFactory, NotificationFactory    │");
    Console.WriteLine("  ├─────────────────┼────────────────────────────────────────────┤");
    Console.WriteLine("  │ Singleton       │ Logger                                      │");
    Console.WriteLine("  └─────────────────┴────────────────────────────────────────────┘");
    Console.WriteLine();
  }
}
