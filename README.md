# Akıllı Kampüs Duyuru ve Bildirim Yönetim Sistemi

**BİL 3204 – Yazılım Mimari ve Tasarımı | Final Projesi**

---

## Proje Amacı

Bu proje, bir üniversite kampüsünde yapılan duyuruların (sınav, etkinlik, yemekhane menüsü, kütüphane vb.) farklı kullanıcı tiplerine (öğrenci, öğretmen) otomatik olarak iletilmesini simüle eden bir **C# Console Application** uygulamasıdır.

Amaç yalnızca çalışan bir uygulama değil; **katmanlı mimari** prensiplerine uygun, **tasarım desenleri** ile geliştirilmiş, genişletilebilir ve dokümante edilmiş bir yazılım çözümü sunmaktır.

---

## Kullanılan Teknolojiler

| Teknoloji | Açıklama |
|-----------|----------|
| **C#** | Ana programlama dili |
| **.NET 9.0** | Çalışma zamanı ve SDK |
| **Console Application** | Kullanıcı arayüzü (konsol tabanlı) |
| **Katmanlı Mimari** | Domain, Application, Infrastructure, Presentation |

---

## Katmanlı Mimari

Proje dört katmandan oluşur. Her katmanın tek bir sorumluluğu vardır ve bağımlılıklar içe doğru (Domain'e) yönelir.

```
src/
├── Domain/           → Varlıklar, enum'lar, arayüzler (çekirdek iş kuralları)
├── Application/      → İş akışı servisleri (AnnouncementService, NotificationService)
├── Infrastructure/   → Desen uygulamaları, fabrikalar, observer'lar, veri erişimi
└── Presentation/     → Program.cs, DemoScenario, CompositionRoot
```

### Katman Bağımlılıkları

```
Presentation → Application, Infrastructure
Application  → Domain
Infrastructure → Application, Domain
Domain       → (bağımsız)
```

| Katman | Sorumluluk | Örnek Sınıflar |
|--------|------------|----------------|
| **Domain** | İş varlıkları ve sözleşmeler | `User`, `ExamAnnouncement`, `IObserver`, `ISubject` |
| **Application** | İş akışı koordinasyonu | `AnnouncementService`, `NotificationService` |
| **Infrastructure** | Teknik uygulamalar | `AnnouncementFactory`, `Logger`, `AnnouncementPublisher` |
| **Presentation** | Giriş noktası ve demo | `Program`, `DemoScenario`, `CompositionRoot` |

---

## Kullanılan Tasarım Desenleri

### 1. Observer Pattern

Yeni bir duyuru yayınlandığında ilgili kullanıcıların otomatik bilgilendirilmesi için kullanılır.

| Sınıf | Rol |
|-------|-----|
| `IObserver` | Gözlemci arayüzü |
| `ISubject` | Konu (yayıncı) arayüzü |
| `AnnouncementPublisher` | Duyuruyu abonelere iletir |
| `StudentObserver` | Öğrenci bildirimlerini işler |
| `TeacherObserver` | Öğretmen bildirimlerini işler |
| `ObserverRegistrar` | Kullanıcıyı gözlemci olarak kaydeder |

### 2. Factory Pattern

Duyuru ve bildirim nesnelerinin merkezi ve yönetilebilir şekilde üretilmesi için kullanılır.

| Sınıf | Rol |
|-------|-----|
| `AnnouncementFactory` | Duyuru tipine göre nesne üretir (`ExamAnnouncement`, `EventAnnouncement` vb.) |
| `NotificationFactory` | Bildirim kanalına göre nesne üretir (`EmailNotification`, `SmsNotification`, `PushNotification`) |

### 3. Singleton Pattern

Sistem genelinde yalnızca bir loglama örneği olması gerektiği için `Logger` sınıfında kullanılır.

| Sınıf | Rol |
|-------|-----|
| `Logger` | Tek global log örneği (`Logger.Instance`) |
| `IAppLogger` | Application katmanına sunulan log arayüzü |

---

## Çalıştırma Adımları

### Gereksinimler

- [.NET 9.0 SDK](https://dotnet.microsoft.com/download) yüklü olmalıdır.

### Projeyi Derleme

```bash
dotnet build AkilliKampus.sln
```

### Demo Senaryosunu Çalıştırma

```bash
dotnet run --project src/Presentation/AkilliKampus.Presentation.csproj
```

Uygulama başladığında PDF gereksinimlerindeki örnek senaryo otomatik olarak çalışır:

1. Sisteme 2 öğrenci ve 1 öğretmen eklenir.
2. Her kullanıcının bildirim tercihleri belirlenir.
3. Yönetici yeni bir sınav duyurusu oluşturur.
4. `AnnouncementFactory` uygun duyuru nesnesini üretir.
5. Duyuru yayınlanır.
6. Observer Pattern ile kullanıcılar bilgilendirilir.
7. `NotificationFactory` uygun bildirim kanalını üretir.
8. Bildirimler konsolda gösterilir.
9. `Logger` işlem kaydı tutar.

---

## Örnek Konsol Çıktısı

```
╔══════════════════════════════════════════════════════════╗
║   AKILLI KAMPÜS DUYURU VE BİLDİRİM YÖNETİM SİSTEMİ      ║
║              Demo Senaryo - Final Projesi                ║
╚══════════════════════════════════════════════════════════╝

── ADIM 1 ── Kullanıcılar sisteme ekleniyor...
[LOG] Gözlemci eklendi: Ali Yılmaz (Student)
[LOG] Kullanıcı sisteme eklendi: Ali Yılmaz (Student)
[LOG] Gözlemci eklendi: Ayşe Demir (Student)
[LOG] Kullanıcı sisteme eklendi: Ayşe Demir (Student)
[LOG] Gözlemci eklendi: Mehmet Kaya (Teacher)
[LOG] Kullanıcı sisteme eklendi: Mehmet Kaya (Teacher)

── ADIM 2 ── Kullanıcı bildirim tercihleri ayarlanıyor...
[LOG] Bildirim tercihleri güncellendi: Ali Yılmaz
[LOG] Bildirim tercihleri güncellendi: Ayşe Demir
[LOG] Bildirim tercihleri güncellendi: Mehmet Kaya

── ADIM 3 ── Yönetici yeni bir sınav duyurusu oluşturuyor...
[LOG] Duyuru oluşturuldu: [Exam] BIL3204 Final Sınavı
  ✓ ExamAnnouncement nesnesi üretildi → ExamAnnouncement

── ADIM 4 ── Duyuru yayınlanıyor...
E-posta bildirimi gönderildi... Alıcı: Ali Yılmaz | Mesaj: [Öğrenci] BIL3204 Final Sınavı: ...
Mobil bildirim gönderildi... Alıcı: Ali Yılmaz | Mesaj: [Öğrenci] BIL3204 Final Sınavı: ...
[LOG] Öğrenci 'Ali Yılmaz' duyuru aldı: BIL3204 Final Sınavı (15.06.2026)
SMS bildirimi gönderildi... Alıcı: Ayşe Demir | Mesaj: [Öğrenci] BIL3204 Final Sınavı: ...
E-posta bildirimi gönderildi... Alıcı: Mehmet Kaya | Mesaj: [Öğretmen] BIL3204 Final Sınavı: ...
SMS bildirimi gönderildi... Alıcı: Mehmet Kaya | Mesaj: [Öğretmen] BIL3204 Final Sınavı: ...
[LOG] Duyuru yayınlandı: BIL3204 Final Sınavı

── ADIM 5 ── Senaryo tamamlandı!
```

---

## Yapay Zekâ Kullanım Açıklaması

Bu proje geliştirilirken **Cursor IDE** içindeki yapay zekâ asistanı (Claude) kullanılmıştır.

### Yapay Zekânın Kullanıldığı Alanlar

| Alan | Açıklama |
|------|----------|
| **Mimari tasarım** | Katmanlı mimari yapısının planlanması ve klasör organizasyonu |
| **Tasarım desenleri** | Observer, Factory ve Singleton desenlerinin uygulanması |
| **Kod üretimi** | Domain varlıkları, servisler, arayüzler ve Infrastructure sınıfları |
| **Demo senaryosu** | PDF gereksinimlerine uygun çalışan demo akışının oluşturulması |
| **Kod inceleme** | Katman bağımlılıkları, tekrarlayan kodlar ve isimlendirme tutarsızlıklarının düzeltilmesi |
| **Dokümantasyon** | README ve kod içi açıklama yorumlarının yazılması |

### Geliştirme Süreci

Proje adım adım prompt'lar ile geliştirilmiştir:

1. Katmanlı mimari iskeleti ve temel arayüzler
2. Domain varlıkları (User, Announcement hiyerarşisi)
3. Observer Pattern uygulaması
4. Factory Pattern (bildirim ve duyuru nesneleri)
5. Singleton Pattern (Logger)
6. Application Layer (AnnouncementService)
7. Demo senaryosu ve proje genel incelemesi

Yapay zekâ her adımda kod üretmiş; mimari kararlar ve desen seçimleri proje gereksinimlerine (BİL 3204 Final Projesi PDF) göre yönlendirilmiştir. Üretilen kodlar derlenmiş, çalıştırılmış ve gerekli düzeltmeler yapılmıştır.

---

## Lisans

Bu proje BİL 3204 Yazılım Mimari ve Tasarımı dersi kapsamında eğitim amaçlı geliştirilmiştir.
