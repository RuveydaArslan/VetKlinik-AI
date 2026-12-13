# 📐 VetKlinik-AI Diyagramları

Bu klasör projenin tasarım diyagramlarını içerir. Diyagramlar [Mermaid](https://mermaid.js.org/) ile yazılmıştır; GitHub bu sayfada otomatik çizer. Her diyagramın ayrıca **PNG** hali de klasörde bulunur (sunum veya rapor için).

[← Ana README'ye dön](../../README.md)

| # | Diyagram | Tür (UML) | PNG |
|---|---|---|---|
| 1 | [Veritabanı (ER)](#1-veritabanı-er-diyagramı) | Varlık–İlişki | [er-diyagrami.png](er-diyagrami.png) |
| 2 | [Mimari](#2-mimari-diyagramı) | Bileşen / katman | [mimari.png](mimari.png) |
| 3 | [Kullanım senaryoları](#3-kullanım-senaryoları-use-case) | Use Case | [use-case.png](use-case.png) |
| 4 | [Servis katmanı sınıfları](#4-sınıf-diyagramı-servis-katmanı) | Sınıf (Class) | [sinif-diyagrami.png](sinif-diyagrami.png) |
| 5 | [Randevu durumları](#5-randevu-durum-diyagramı) | Durum (State) | [randevu-durumlari.png](randevu-durumlari.png) |
| 6 | [Asistanla randevu alma](#6-sıralı-akış-asistanla-randevu-alma) | Sıralı akış (Sequence) | [randevu-sequence.png](randevu-sequence.png) |

---

## 1. Veritabanı (ER) Diyagramı

Veritabanı **EF Core Code First** ile modellerden üretilir (`VetKlinik/Models`, `VetKlinik/Data/ApplicationDbContext.cs`) ve migration'larla oluşturulur.

```mermaid
erDiagram
    AspNetUsers ||--o{ Pet : "sahibidir"
    AspNetUsers |o--o| Veterinarian : "hesabı"
    AspNetUsers ||--o{ McpAnahtari : "sahibidir"
    Clinic ||--o{ ClinicWorkingHour : "çalışma saatleri"
    Clinic ||--o{ Service : "sunar"
    Clinic ||--o{ Veterinarian : "çalıştırır"
    Veterinarian }o--o{ Specialty : "uzmanlık (VeterinarianSpecialties)"
    Veterinarian }o--o{ Service : "verebilir (VeterinarianServices)"
    Veterinarian ||--o{ VetAvailability : "müsaitlik"
    Pet ||--o{ Vaccination : "aşıları"
    Pet ||--o{ Appointment : "randevuları"
    Veterinarian ||--o{ Appointment : "yapar"
    Service ||--o{ Appointment : "için"
    Appointment ||--o| ExaminationNote : "muayene notu"

    AspNetUsers {
        string Id PK
        string FullName
        string Email
        string PasswordHash
    }
    Clinic {
        int Id PK
        string Name
        string Address
        string Phone
        string Email
        string Description
    }
    ClinicWorkingHour {
        int Id PK
        int ClinicId FK
        int Day
        time OpenTime
        time CloseTime
        bool IsClosed
    }
    Service {
        int Id PK
        int ClinicId FK
        string Name
        string Description
        int DurationMinutes
        decimal Price
        bool IsActive
    }
    Specialty {
        int Id PK
        string Name
        string Description
    }
    Veterinarian {
        int Id PK
        int ClinicId FK
        string UserId FK
        string FullName
        string Title
        string Phone
        string Biography
        bool IsActive
    }
    VetAvailability {
        int Id PK
        int VeterinarianId FK
        int Day
        time StartTime
        time EndTime
    }
    Pet {
        int Id PK
        string OwnerId FK
        string Name
        string Species
        string Breed
        date BirthDate
        decimal Weight
        string PhotoPath
        datetime CreatedAt
    }
    Vaccination {
        int Id PK
        int PetId FK
        string VaccineName
        date DateGiven
        date NextDoseDate
        string Notes
    }
    Appointment {
        int Id PK
        int PetId FK
        int VeterinarianId FK
        int ServiceId FK
        datetime StartTime
        datetime EndTime
        int DurationMinutes
        decimal Price
        string Status
        string OwnerNote
        string RejectionReason
        datetime CreatedAt
    }
    ExaminationNote {
        int Id PK
        int AppointmentId FK
        string Complaint
        string Diagnosis
        string Treatment
        string Notes
        datetime CreatedAt
    }
    McpAnahtari {
        int Id PK
        string UserId FK
        string Ad
        string AnahtarHash
        string OnEk
        datetime OlusturulmaTarihi
        datetime SonKullanim
        datetime IptalTarihi
    }
```

**Tablolar**

| Tablo | Açıklama |
|---|---|
| `AspNetUsers` | Identity kullanıcıları (Admin, Veteriner, Üye). `FullName` alanı `ApplicationUser` ile eklendi. |
| `Clinic` | Klinik bilgileri (ad, adres, telefon). |
| `ClinicWorkingHour` | Kliniğin haftanın her günü için açılış–kapanış saati; `IsClosed` ile kapalı gün. |
| `Service` | Muayene, aşı, kısırlaştırma vb. hizmetler; süre (dk) ve ücret. |
| `Specialty` | Uzmanlık alanları (Cerrahi, Dermatoloji ...). |
| `Veterinarian` | Hekimler; isteğe bağlı olarak bir kullanıcı hesabına (`UserId`) bağlanır. |
| `VetAvailability` | Hekimin haftalık çalışma saatleri. |
| `Pet` | Evcil hayvanlar; `OwnerId` ile sahibine bağlıdır. |
| `Vaccination` | Aşı kayıtları; `NextDoseDate` ile yaklaşan / geciken aşı hesaplanır. |
| `Appointment` | Randevular; başlangıç–bitiş, süre, ücret ve durum. |
| `ExaminationNote` | Tamamlanan randevunun muayene notu (şikâyet, teşhis, tedavi). |
| `McpAnahtari` | Üyelerin MCP anahtarları (SHA-256 özeti, ön ek, son kullanım, iptal tarihi). |

**İlişkiler ve kurallar**
- **Bire-çok:** Klinik → hizmet / hekim / çalışma saati; hekim → müsaitlik / randevu; hayvan → aşı / randevu; kullanıcı → hayvan / MCP anahtarı.
- **Çoka-çok:** Veteriner ↔ Uzmanlık (`VeterinarianSpecialties`), Veteriner ↔ Hizmet (`VeterinarianServices`) ara tabloları.
- **Bire-sıfır/bir:** Randevu → muayene notu; kullanıcı hesabı → veteriner.
- **Silme davranışı:** Randevusu olan hayvan, hekim veya hizmet silinemez (`Restrict`); hayvan silinince aşıları da silinir (`Cascade`); hekimin hesabı silinirse hekim kaydı kalır (`SetNull`).
- `Appointment.Status` enum'u veritabanında metin olarak tutulur (`Bekliyor`, `Onaylandi` ...). `DurationMinutes` ve `Price` randevu anında hizmetten kopyalanır; hizmet fiyatı sonradan değişse de eski randevular etkilenmez.
- Identity'nin diğer tabloları (`AspNetRoles`, `AspNetUserRoles`, `AspNetUserClaims` ...) sadelik için gösterilmemiştir.

---

## 2. Mimari Diyagramı

Uygulamanın üç giriş kapısı vardır: **web sayfaları (MVC)**, **REST API** ve **MCP sunucusu**. Üçü de aynı **servis katmanını** çağırır; çakışma kontrolü, sahiplik (IDOR) kontrolü gibi kurallar tek yerde yazılmıştır ve her kapıda aynı şekilde çalışır.

```mermaid
flowchart TB
    T["🌐 Tarayıcı<br/>(Üye / Veteriner / Admin)"]
    J["⚙️ jQuery AJAX · Swagger · curl"]
    A["🤖 Yapay zekâ istemcisi<br/>(MCP Inspector, Claude, VS Code)"]

    subgraph Uygulama["ASP.NET Core MVC (.NET 10)"]
        MVC["MVC Controller'lar<br/>+ Areas (Admin, Vet)<br/><i>Çerez oturumu (Identity)</i>"]
        API["REST API<br/>/api/... · DTO<br/><i>Çerez oturumu → 401/403</i>"]
        MCP["MCP Sunucusu<br/>/mcp · 6 araç<br/><i>Bearer vk_... anahtarı</i>"]
        SRV["Servis Katmanı<br/>AppointmentService, PetService, VetService,<br/>VaccinationService, ReportService ..."]
        EF["EF Core · LINQ<br/>ApplicationDbContext"]
    end

    DB[("SQL Server<br/>VetKlinikDb")]

    T --> MVC
    J --> API
    A --> MCP
    MVC --> SRV
    API --> SRV
    MCP --> SRV
    SRV --> EF --> DB
```

- **MVC:** Razor görünümleri; Admin ve Veteriner panelleri `Areas` altında.
- **REST API:** `[ApiController]`, DTO'lar; oturum yoksa 401, rol yetmiyorsa 403 döner.
- **MCP:** `/mcp` ucu; kullanıcıya özel `vk_...` anahtarıyla (Bearer) kimlik doğrulanır.
- **Servis katmanı:** `VetKlinik/Services`; tüm LINQ sorguları ve iş kuralları burada.

---

## 3. Kullanım Senaryoları (Use Case)

Hangi aktörün sistemde neler yapabildiğini gösterir. Yetkiler ASP.NET Core Identity rolleriyle (`Admin`, `Veteriner`, `Uye`) uygulanır.

```mermaid
flowchart LR
    Z(("👤 Ziyaretçi"))
    U(("🐶 Üye"))
    V(("🩺 Veteriner"))
    AD(("🛡️ Admin"))
    AI(("🤖 YZ Asistanı"))

    subgraph Sistem["VetKlinik"]
        z1([Hizmet ve hekimleri görüntüle])
        z2([Kayıt ol / Giriş yap])
        u1([Evcil hayvan ekle / düzenle / sil])
        u2([Aşı takvimini görüntüle])
        u3([Randevu al / iptal et])
        u4([MCP anahtarı oluştur / iptal et])
        v1([Randevu onayla / reddet])
        v2([Muayeneyi tamamla, not yaz])
        v3([Aşı kaydı ekle / düzenle])
        v4([Hasta listesi ve geçmişi])
        a1([Klinik, çalışma saati, hizmet yönetimi])
        a2([Uzmanlık ve veteriner yönetimi])
        a3([Tüm randevuları yönet])
        a4([Hizmet bazlı ciro raporu])
        m1([Uygun saatleri sorgula])
        m2([Aşı takvimini sorgula])
        m3([Randevu oluştur])
    end

    Z --- z1 & z2
    U --- u1 & u2 & u3 & u4
    V --- v1 & v2 & v3 & v4
    AD --- a1 & a2 & a3 & a4
    AI --- m1 & m2 & m3
```

- **Ziyaretçi:** Giriş yapmadan hizmetleri ve hekimleri görür, kayıt olur.
- **Üye:** Yalnızca kendi hayvanlarını, aşılarını ve randevularını görür ve yönetir.
- **Veteriner:** Kendisine gelen randevuları onaylar / reddeder, muayene notu yazar, aşı kaydı ekler.
- **Admin:** Klinik, hizmet, uzmanlık ve hekim tanımlarını yapar; tüm randevuları görür; ciro raporunu alır.
- **YZ Asistanı:** Üyenin oluşturduğu MCP anahtarıyla **o üyenin adına** çalışır; başka üyenin verisine erişemez.

---

## 4. Sınıf Diyagramı (Servis Katmanı)

Controller'ların ve MCP araçlarının servislere **arayüz (interface)** üzerinden bağlandığını gösterir. Servisler `Program.cs` içinde `AddScoped` ile **bağımlılık enjeksiyonuna** (DI) kaydedilir; controller'lar somut sınıfı değil arayüzü ister.

```mermaid
classDiagram
    direction TB
    class IslemSonucu {
        +bool Basarili
        +string Mesaj
        +Basari(mesaj) IslemSonucu
        +Hata(mesaj) IslemSonucu
    }
    class IAppointmentService {
        <<interface>>
        +ValidateAsync(talep)
        +GetAvailableSlotsAsync(hizmetId, tarih)
        +GetMonthlyAvailabilityAsync(hizmetId, yil, ay)
        +CreateAsync(talep, userId) IslemSonucu
        +CancelAsync(id, userId) IslemSonucu
        +ApproveAsync(id, userId, admin) IslemSonucu
        +RejectAsync(id, neden, userId, admin) IslemSonucu
        +CompleteAsync(id, not, userId, admin) IslemSonucu
        +GetForOwnerAsync(userId)
        +GetForVetAsync(vetId)
    }
    class IPetService {
        <<interface>>
        +GetByOwnerAsync(userId)
        +GetByIdAsync(id, userId)
        +GetByNameAsync(ad, userId)
        +CreateAsync(pet)
        +UpdateAsync(pet, userId)
        +DeleteAsync(id, userId)
    }
    class IVaccinationService {
        <<interface>>
        +GetForOwnerAsync(petId, userId)
        +CreateAsync(asi)
        +UpdateAsync(asi)
        +DeleteAsync(id)
    }
    class IVetService {
        <<interface>>
        +SearchAsync(uzmanlik, hizmetId)
        +GetByServiceAsync(hizmetId)
        +AddAvailabilityAsync(musaitlik)
    }
    class IServiceCatalogService {
        <<interface>>
        +GetAllAsync()
        +CreateAsync(hizmet)
    }
    class IReportService {
        <<interface>>
        +GetServiceReportAsync(baslangic, bitis)
    }
    class ApplicationDbContext {
        +DbSet~Appointment~ Appointments
        +DbSet~Pet~ Pets
        +DbSet~Vaccination~ Vaccinations
        +DbSet~Veterinarian~ Veterinarians
        +DbSet~Service~ Services
    }

    class AppointmentsController_MVC["AppointmentsController (MVC)"]
    class AppointmentsController_API["Api.AppointmentsController"]
    class VetsController_API["Api.VetsController"]
    class ReportsController_API["Api.ReportsController"]
    class VetKlinikAraclari["VetKlinikAraclari (MCP)"]

    AppointmentService ..|> IAppointmentService
    PetService ..|> IPetService
    VaccinationService ..|> IVaccinationService
    VetService ..|> IVetService
    ServiceCatalogService ..|> IServiceCatalogService
    ReportService ..|> IReportService

    AppointmentsController_MVC --> IAppointmentService
    AppointmentsController_MVC --> IPetService
    AppointmentsController_API --> IAppointmentService
    VetsController_API --> IVetService
    VetsController_API --> IAppointmentService
    ReportsController_API --> IReportService
    VetKlinikAraclari --> IAppointmentService
    VetKlinikAraclari --> IPetService
    VetKlinikAraclari --> IVaccinationService
    VetKlinikAraclari --> IServiceCatalogService

    AppointmentService --> ApplicationDbContext
    PetService --> ApplicationDbContext
    AppointmentService ..> IslemSonucu : döner
```

- Kesikli çizgi + üçgen (`..|>`): sınıf arayüzü **uygular** (ör. `AppointmentService` → `IAppointmentService`).
- Düz ok (`-->`): **kullanır / bağımlıdır** (ör. `VetKlinikAraclari` MCP araçları dört servisi kullanır).
- İşlem yapan metotlar `IslemSonucu` döner (`Basarili`, `Mesaj`). MVC bunu ekranda bildirim kutusu, API `400 Bad Request`, MCP ise araç cevabı olarak gösterir; hata mesajı her yerde aynıdır.
- Diğer servisler (`ClinicService`, `SpecialtyService`, `FotografService`, `McpAnahtarService`) aynı yapıdadır; diyagramı sade tutmak için gösterilmemiştir.

---

## 5. Randevu Durum Diyagramı

Bir randevunun yaşam döngüsü. Geçişler `AppointmentService` içinde kontrol edilir; izin verilmeyen bir geçiş (ör. reddedilmiş randevuyu onaylama) hata mesajıyla engellenir.

```mermaid
stateDiagram-v2
    [*] --> Bekliyor : Üye randevu alır<br/>(web, API veya MCP)
    Bekliyor --> Onaylandi : Veteriner / Admin onaylar
    Bekliyor --> Reddedildi : Veteriner / Admin reddeder (gerekçe ile)
    Bekliyor --> IptalEdildi : Üye iptal eder
    Onaylandi --> IptalEdildi : Üye iptal eder
    Onaylandi --> Tamamlandi : Muayene notu yazılır
    Reddedildi --> [*]
    IptalEdildi --> [*]
    Tamamlandi --> [*]
```

| Geçiş | Kim yapar | Kural |
|---|---|---|
| → Bekliyor | Üye (web, API, MCP) | Hekim o gün çalışıyor olmalı, klinik açık olmalı, saat dolu olmamalı |
| Bekliyor → Onaylandı | Veteriner (kendi randevusu) / Admin | Yalnızca bekleyen randevu onaylanır |
| Bekliyor → Reddedildi | Veteriner / Admin | Gerekçe yazılır, saat boşa çıkar |
| Bekliyor / Onaylandı → İptal | Üye (kendi randevusu) | Geçmiş randevu iptal edilemez |
| Onaylandı → Tamamlandı | Veteriner / Admin | Randevu günü gelmiş olmalı, teşhis zorunlu |

Çakışma kontrolüne yalnızca **Bekliyor** ve **Onaylandı** randevular girer:
`yeniBaşlangıç < mevcutBitiş && mevcutBaşlangıç < yeniBitiş`

---

## 6. Sıralı Akış: Asistanla Randevu Alma

Üyenin yapay zekâ asistanına "randevu al" demesinden veritabanına kayıt düşmesine kadar olan akış.

```mermaid
sequenceDiagram
    actor K as Üye
    participant A as YZ Asistanı
    participant M as /mcp (MCP Sunucusu)
    participant S as AppointmentService
    participant D as SQL Server

    K->>A: "Pamuk için yarın genel muayene randevusu al"
    A->>M: hizmetleri_listele (Bearer vk_...)
    M-->>A: Genel Muayene (id: 1, 30 dk, 500 ₺)
    A->>M: uygun_saatler(hizmetId: 1, tarih)
    M->>S: GetAvailableSlotsAsync
    S->>D: Hekim müsaitliği + dolu randevular (LINQ)
    S-->>M: Boş hekim ve saatler
    M-->>A: Ayşe Yılmaz: 09:00, 09:30, 10:00 ...
    A->>M: randevu_olustur(Pamuk, 1, hekimId, 10:00)
    M->>S: CreateAsync (sahiplik + çakışma kontrolü)
    S->>D: INSERT Appointment (Bekliyor)
    M-->>A: Randevu oluşturuldu, onay bekliyor
    A-->>K: "Yarın 10:00'a randevunuz alındı, veteriner onayı bekleniyor."
```

1. Asistan her istekte üyenin `vk_...` anahtarını `Authorization: Bearer` başlığıyla gönderir; anahtar geçersizse sunucu **401** döner.
2. `uygun_saatler` aracı, web sayfasındaki takvimin kullandığı **aynı** `GetAvailableSlotsAsync` metodunu çağırır.
3. `randevu_olustur` aracı hayvanın gerçekten bu üyeye ait olduğunu ve saatin boş olduğunu kontrol eder; randevu **Bekliyor** durumunda oluşur ve veteriner onayına düşer.
