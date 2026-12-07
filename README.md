# 🐾 Yapay Zekâ Destekli Veteriner Kliniği Randevu ve Hasta Takip Sistemi

**Öğrenci No:** B241210100<br>
**Ad Soyad:** Rüveyda ARSLAN<br>
**Ders Grubu:** 2. Öğretim A Grubu<br>
**Ders:** Web Programlama – Sakarya Üniversitesi Bilgisayar Mühendisliği<br>

---

## İçindekiler

1. [Proje Hakkında](#proje-hakkında)
2. [Özellikler](#özellikler)
3. [Kullanılan Teknolojiler](#kullanılan-teknolojiler)
4. [Kurulum ve Çalıştırma](#kurulum-ve-çalıştırma)
5. [Giriş Bilgileri ve Roller](#giriş-bilgileri-ve-roller)
6. [Veritabanı (ER Diyagramı)](#veritabanı-er-diyagramı)
7. [Ekran Görüntüleri](#ekran-görüntüleri)
8. [REST API](#rest-api)
9. [MCP Sunucusu](#mcp-sunucusu)
10. [Güvenlik](#güvenlik)
11. [Proje Yapısı](#proje-yapısı)

---

## Proje Hakkında

**VetKlinik-AI**, ASP.NET Core MVC ile geliştirilen bir veteriner kliniği randevu ve hasta takip sistemidir. Uygulama ile:

- Veteriner kliniklerinin çalışma saatleri ve sundukları hizmetler (muayene, aşı, kısırlaştırma, diş temizliği, tıraş ve bakım vb.) süre ve ücretleriyle birlikte yönetilebilir.
- Veteriner hekimler uzmanlık alanları, verebildikleri hizmetler ve müsaitlik saatleriyle sisteme tanımlanabilir.
- Hayvan sahipleri sisteme üye olup birden fazla evcil hayvan kaydedebilir; her hayvanın aşı geçmişi ve muayene notları takip edilebilir.
- Hayvan sahipleri hekimin müsaitliğine ve mevcut randevulara göre çakışma kontrolü yapılan randevular alabilir; randevular Admin veya ilgili veteriner tarafından onaylanır ya da reddedilir.

Uygulama ayrıca bir **MCP (Model Context Protocol) sunucusu** içerir. Böylece bir yapay zekâ asistanı uygulamanın işlevlerini araç olarak çağırabilir. Örneğin hayvan sahibi asistana *"Pamuk'un bir sonraki aşısı ne zaman?"* diye sorduğunda cevap doğrudan bu uygulamadan alınır.

Tüm iş kuralları (çakışma kontrolü, sahiplik kontrolü, çalışma saati kontrolü vb.) **servis katmanında** (`VetKlinik/Services`) yazılmıştır. MVC sayfaları, REST API ve MCP araçları **aynı servisleri** kullanır; böylece kural her yerde aynı şekilde uygulanır.

## Özellikler

- [x] Klinik, hizmet ve çalışma saati yönetimi
- [x] Veteriner hekim, uzmanlık alanı ve müsaitlik yönetimi
- [x] Üyelik sistemi ve evcil hayvan kaydı (fotoğraf yükleme dahil)
- [x] Aşı kayıtları (yaklaşan / geciken aşı uyarıları) ve muayene notları
- [x] Çakışma kontrollü randevu sistemi, uygun gün/saat takvimi ve onay mekanizması
- [x] Rol bazlı yetkilendirme (Admin, Veteriner, Üye) ve IDOR koruması
- [x] LINQ sorguları kullanan REST API (DTO ile, Swagger dokümantasyonu)
- [x] Yapay zekâ asistanları için kimlik doğrulamalı MCP sunucusu (6 araç)
- [x] İstemci ve sunucu tarafı Türkçe doğrulama mesajları
- [x] Admin paneli ve hizmet bazlı ciro raporu

## Kullanılan Teknolojiler

| Katman | Teknoloji |
|---|---|
| Uygulama | ASP.NET Core MVC (.NET 10 LTS), C#, Areas (Admin, Vet) |
| Veri erişimi | Entity Framework Core 10 (Code First, Migration), LINQ |
| Veritabanı | SQL Server (LocalDB) |
| Kimlik / Yetki | ASP.NET Core Identity, rol bazlı yetkilendirme |
| API | ASP.NET Core Web API, DTO, OpenAPI + Swagger UI |
| Yapay zekâ | ModelContextProtocol.AspNetCore (MCP C# SDK), Streamable HTTP |
| Arayüz | Bootstrap 5, HTML5, CSS3, JavaScript, jQuery (AJAX), jQuery Validation |

## Kurulum ve Çalıştırma

**Gereksinimler:** .NET 10 SDK, SQL Server LocalDB (Visual Studio 2022/2026 ile birlikte gelir).

```bash
git clone https://github.com/RuveydaArslan/VetKlinik-AI.git
cd VetKlinik-AI/VetKlinik
dotnet run --launch-profile https
```

veya Visual Studio'da `VetKlinik-AI.slnx` açılıp **F5** ile çalıştırılır.

- Uygulama ilk açılışta **migration'ları otomatik uygular** ve **örnek verileri** (klinik, hizmetler, hekimler, üye, evcil hayvanlar, aşılar, randevular) ekler. Ayrıca `Update-Database` çalıştırmaya gerek yoktur.
- Adresler: `https://localhost:7017` (uygulama), `https://localhost:7017/swagger` (API dokümantasyonu), `http://localhost:5177/mcp` (MCP sunucusu).
- Bağlantı dizesi `appsettings.json` içindedir ve Windows kimlik doğrulaması (`Trusted_Connection`) kullanır; depoda parola veya API anahtarı bulunmaz.

## Giriş Bilgileri ve Roller

| Rol | E-posta | Şifre | Yetkiler |
|---|---|---|---|
| **Admin** | `B241210100@sakarya.edu.tr` | `sau` | Klinik, hizmet, uzmanlık, veteriner yönetimi; tüm randevuları görme, onaylama/reddetme; ciro raporu |
| **Veteriner** | `ayse.yilmaz@vetklinik.com` | `123` | Kendi randevularını onaylama/reddetme/tamamlama, muayene notu, hasta listesi, aşı kaydı |
| **Veteriner** | `mehmet.kaya@vetklinik.com`, `zeynep.demir@vetklinik.com` | `123` | (aynı) |
| **Üye** | `uye@vetklinik.com` (Elif Öztürk) | `123` | Kendi evcil hayvanları, aşı takvimi, randevu alma/iptal, MCP anahtarı |

Yeni kullanıcılar **Kayıt Ol** sayfasından üye olarak kaydolur. Örnek şifreler yalnızca test/sunum içindir.

## Veritabanı (ER Diyagramı)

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

**Notlar:**
- `Appointment.Status` enum değeri veritabanında metin olarak tutulur: `Bekliyor`, `Onaylandi`, `Reddedildi`, `Tamamlandi`, `IptalEdildi`.
- Randevudaki `DurationMinutes` ve `Price`, randevu anındaki hizmet bilgisinden kopyalanır; hizmet fiyatı sonradan değişse de eski randevular etkilenmez.
- Veteriner–Uzmanlık ve Veteriner–Hizmet ilişkileri çoka-çoktur (`VeterinarianSpecialties`, `VeterinarianServices` ara tabloları).
- MCP anahtarları veritabanında **SHA-256 özeti** olarak saklanır; anahtarın kendisi yalnızca oluşturulduğu anda bir kez gösterilir.
- Identity'nin diğer tabloları (`AspNetRoles`, `AspNetUserRoles` vb.) diyagramda gösterilmemiştir.

## Ekran Görüntüleri

Görüntüler `docs/screenshots/` klasöründedir; bağlantıya tıklayınca açılır.

| Bölüm | Ekran | Açıklama |
|---|---|---|
| Giriş / Kayıt | [Giriş sayfası](docs/screenshots/giris.png) | Türkçe, lacivert-mor temalı giriş ekranı |
| Giriş / Kayıt | [Kayıt sayfası](docs/screenshots/kayit.png) | Yeni kullanıcılar Üye rolüyle kaydolur |
| Üye | [Panelim](docs/screenshots/uye-panelim.png) | Hayvanlar, yaklaşan randevular ve aşı uyarıları |
| Üye | [Evcil hayvan detayı](docs/screenshots/uye-evcil-hayvan-detay.png) | Aşı takvimi ve randevu geçmişi |
| Üye | [Randevu al](docs/screenshots/randevu-al-takvim.png) | Müsait günler takvimde renkli; saatler AJAX ile `/api/vets/available` ucundan gelir |
| Veteriner | [Randevularım](docs/screenshots/veteriner-randevularim.png) | Bekleyen randevuları onaylama / reddetme / tamamlama |
| Admin | [Yönetim paneli](docs/screenshots/admin-dashboard.png) | Özet sayılar ve hızlı erişim |
| Admin | [Veteriner formu](docs/screenshots/admin-veteriner-form.png) | Uzmanlık, hizmet ve hesap atama |
| Admin | [Randevu filtreleme](docs/screenshots/admin-randevular-filtre.png) | Tarih, hekim ve duruma göre filtre |
| Güvenlik | [Yetki kontrolü (IDOR)](docs/screenshots/yetki-404.png) | Başka üyenin hayvanının adresi elle yazılınca 404 döner |
| REST API | [Swagger](docs/screenshots/api-swagger-genel.png) | Tüm API uçlarının dokümantasyonu |
| REST API | [Randevu oluşturma – 201](docs/screenshots/api-randevu-201.png) | Başarılı `POST /api/appointments` |
| REST API | [Randevu çakışması – 400](docs/screenshots/api-randevu-400-cakisma.png) | Aynı saate ikinci istek |
| REST API | [Aşı takvimi](docs/screenshots/api-asi-takvimi.png) | `GET /api/pets/{id}/vaccinations` |
| REST API | [Ciro raporu](docs/screenshots/api-rapor.png) | `GET /api/reports/services` (Admin) |
| REST API | [Girişsiz istek – 401](docs/screenshots/curl-401.png) | Oturum yokken API çağrısı |
| MCP | [MCP anahtar sayfası](docs/screenshots/mcp-anahtar-sayfasi.png) | Kişisel `vk_...` anahtarı oluşturma / iptal |
| MCP | [Araç listesi](docs/screenshots/mcp-araclar.png) | MCP Inspector'da 6 araç |
| MCP | [asi_takvimi](docs/screenshots/mcp-asi-takvimi.png) | "Pamuk" için aşı takvimi |
| MCP | [randevu_olustur – başarılı](docs/screenshots/mcp-randevu-olustur.png) | Yazma aracıyla randevu talebi |
| MCP | [randevu_olustur – çakışma](docs/screenshots/mcp-randevu-cakisma.png) | Dolu saate randevu denemesi |
| MCP | [Anahtarsız bağlantı – 401](docs/screenshots/mcp-401-anahtarsiz.png) | `/mcp` ucu korumalı |

## REST API

Tüm uçlar `api/...` altındadır, verileri **DTO** olarak döner ve sorgular servis katmanında **LINQ** ile yazılmıştır. API, MVC ile aynı çerez oturumunu kullanır; giriş yapılmamışsa **401**, rol yetmiyorsa **403** döner (giriş sayfasına yönlendirme yapılmaz). Geliştirme ortamında dokümantasyon: **`https://localhost:7017/swagger`**

### Uç Noktalar

| Metot | Uç | Yetki | Açıklama | Durum kodları |
|---|---|---|---|---|
| GET | `/api/vets?uzmanlik=&hizmetId=&sadeceAktif=true` | Herkes | Hekimleri uzmanlık / hizmete göre filtreler | 200 |
| GET | `/api/vets/{id}` | Herkes | Tek hekim | 200, 404 |
| GET | `/api/vets/available?serviceId=1&date=2026-12-10` | Giriş | Seçilen gün ve hizmet için boş hekim ve saatler | 200, 400, 401 |
| GET | `/api/vets/available-days?serviceId=1&year=2026&month=12` | Giriş | Ay takviminde her günün müsaitlik durumu | 200, 400, 401 |
| GET | `/api/pets` | Üye | Giriş yapan üyenin evcil hayvanları | 200, 401, 403 |
| GET | `/api/pets/{id}/vaccinations` | Giriş | Hayvanın aşı takvimi (yaklaşan / geciken). Üye yalnızca kendi hayvanını görür | 200, 401, 404 |
| GET | `/api/appointments?yaklasan=true` | Üye | Üyenin randevuları | 200, 401, 403 |
| GET | `/api/appointments/{id}` | Üye | Tek randevu (yalnızca kendi randevusu) | 200, 401, 404 |
| POST | `/api/appointments` | Üye | Randevu talebi oluşturur (çakışma kontrolü ile) | 201, 400, 401, 403 |
| GET | `/api/reports/services?baslangic=2026-11-01&bitis=2026-12-31` | Admin | Hizmet bazlı randevu sayısı ve ciro raporu (`GroupBy`, `Sum`) | 200, 400, 401, 403 |

### Örnek: Randevu oluşturma

**İstek**

```http
POST https://localhost:7017/api/appointments
Content-Type: application/json
Cookie: .AspNetCore.Identity.Application=...

{
  "petId": 1,
  "veterinarianId": 1,
  "serviceId": 1,
  "startTime": "2026-12-10T14:00:00",
  "ownerNote": "Son günlerde iştahsız."
}
```

**Cevap – 201 Created** (`Location: /api/appointments/7`)

```json
{
  "id": 7,
  "petId": 1,
  "petName": "Pamuk",
  "serviceName": "Genel Muayene",
  "veterinarianName": "Vet. Hek. Ayşe Yılmaz",
  "startTime": "2026-12-10T14:00:00",
  "endTime": "2026-12-10T14:30:00",
  "durationMinutes": 30,
  "price": 500,
  "status": "Bekliyor",
  "ownerNote": "Son günlerde iştahsız.",
  "rejectionReason": null
}
```

**Aynı saate ikinci istek – 400 Bad Request**

```json
{
  "mesaj": "Vet. Hek. Ayşe Yılmaz 14:00–14:30 arası dolu. Lütfen başka bir saat veya hekim seçin."
}
```

Ekran görüntüleri: [Swagger](docs/screenshots/api-swagger-genel.png) · [201 Created](docs/screenshots/api-randevu-201.png) · [400 Çakışma](docs/screenshots/api-randevu-400-cakisma.png) · [Aşı takvimi](docs/screenshots/api-asi-takvimi.png) · [Ciro raporu](docs/screenshots/api-rapor.png) · [Girişsiz istek (401)](docs/screenshots/curl-401.png)

## MCP Sunucusu

Uygulama, **ModelContextProtocol.AspNetCore** paketiyle `/mcp` adresinde **Streamable HTTP** üzerinden çalışan bir MCP sunucusu sunar. Araçlar, REST API ve MVC ile **aynı servis katmanını** kullanır; bu yüzden çakışma kontrolü, sahiplik kontrolü gibi kurallar MCP'de de aynen geçerlidir.

### Araçlar

| Araç | Tür | Parametreler | Açıklama |
|---|---|---|---|
| `hizmetleri_listele` | Okuma | – | Klinikteki aktif hizmetleri süre ve ücretleriyle listeler |
| `uygun_saatler` | Okuma | `hizmetId`, `tarih` (yyyy-MM-dd) | Seçilen gün için boş hekimleri ve başlangıç saatlerini döner |
| `asi_takvimi` | Okuma | `hayvanAdi` | Kullanıcının hayvanının geçmiş, yaklaşan ve geciken aşıları |
| `randevu_olustur` | **Yazma** | `hayvanAdi`, `hizmetId`, `hekimId`, `tarihSaat` (yyyy-MM-ddTHH:mm), `not` | "Bekliyor" durumunda randevu talebi oluşturur (çakışma kontrolü ile) |
| `randevularim` | Okuma | `sadeceYaklasan` | Kullanıcının randevuları ve durumları |
| `hayvanlarim` | Okuma | – | Kullanıcının evcil hayvanları |

### Kimlik Doğrulama ve Kişiye Özel Veri

- `/mcp` ucu korumalıdır. Üye, uygulamada **🤖 Asistan (MCP)** sayfasından kişisel bir **MCP anahtarı** (`vk_...`) oluşturur ve istemciye `Authorization: Bearer vk_...` başlığıyla ekler.
- Anahtar veritabanında yalnızca SHA-256 özeti olarak saklanır, istenirse iptal edilebilir. Anahtarsız veya geçersiz anahtarla gelen istekler **401** alır.
- Her araç, anahtarın sahibi olan kullanıcının kimliğiyle çalışır: asistan yalnızca **o kullanıcının** hayvanlarını, aşılarını ve randevularını görebilir; başka birinin hayvan adıyla sorgu yapılırsa "bulunamadı" cevabı döner.

Ekran görüntüsü: [MCP anahtar sayfası](docs/screenshots/mcp-anahtar-sayfasi.png)

### İstemci Ayarı (MCP Inspector)

```bash
npx @modelcontextprotocol/inspector
```

- **Transport Type:** Streamable HTTP
- **URL:** `http://localhost:5177/mcp`
- **Custom Headers:** `Authorization: Bearer vk_xxxxxxxxxxxxxxxx` (uygulamadan alınan anahtar)

Claude Desktop / VS Code gibi istemciler için örnek yapılandırma:

```json
{
  "mcpServers": {
    "vetklinik": {
      "type": "http",
      "url": "http://localhost:5177/mcp",
      "headers": { "Authorization": "Bearer vk_xxxxxxxxxxxxxxxx" }
    }
  }
}
```

### Inspector Ekran Görüntüleri

| Ekran | Açıklama |
|---|---|
| [Araç listesi](docs/screenshots/mcp-araclar.png) | Inspector'a bağlanınca görünen 6 araç |
| [asi_takvimi](docs/screenshots/mcp-asi-takvimi.png) | `hayvanAdi = "Pamuk"` için geçmiş ve yaklaşan aşılar |
| [randevu_olustur – başarılı](docs/screenshots/mcp-randevu-olustur.png) | "Bekliyor" durumunda randevu oluşturuldu |
| [randevu_olustur – çakışma](docs/screenshots/mcp-randevu-cakisma.png) | Dolu saat için servis katmanından gelen hata |
| [Anahtarsız bağlantı – 401](docs/screenshots/mcp-401-anahtarsiz.png) | Bearer anahtarı olmadan bağlantı reddedilir |

## Güvenlik

- **Rol bazlı yetkilendirme:** `[Authorize(Roles = ...)]` ile Admin, Veteriner ve Üye alanları ayrılmıştır.
- **IDOR koruması:** Tüm sorgular `OwnerId == girişYapanKullanıcı` (veteriner için kendi randevuları) filtresiyle yapılır; başkasına ait kayıt istendiğinde 404 döner.
- **Doğrulama:** Data Annotations ile sunucu tarafı, jQuery Validation ile istemci tarafı doğrulama; mesajlar Türkçedir. JavaScript kapalıyken de sunucu doğrulaması çalışır.
- **CSRF:** Tüm POST formlarında `[ValidateAntiForgeryToken]`.
- **Hesap kilitleme:** 5 hatalı girişte hesap 5 dakika kilitlenir.
- **Dosya yükleme:** En fazla 2 MB, yalnızca JPG/PNG/WEBP; dosya imzası (magic number) kontrol edilir, dosyalar rastgele (GUID) isimle kaydedilir.
- **Güvenlik başlıkları:** `X-Content-Type-Options`, `X-Frame-Options`, `Referrer-Policy`.
- **Gizli bilgiler:** Depoda parola veya API anahtarı yoktur; MCP anahtarları kullanıcıya özel üretilir ve özet olarak saklanır.

## Proje Yapısı

```
VetKlinik-AI/
├── README.md
├── docs/screenshots/          # Rapor ekran görüntüleri
└── VetKlinik/
    ├── Areas/
    │   ├── Admin/             # Yönetim paneli (klinik, hizmet, uzmanlık, veteriner, randevu)
    │   └── Vet/               # Veteriner paneli (hastalar, aşılar, randevular)
    ├── Controllers/           # Üye sayfaları (Account, Pets, Appointments, McpAnahtarlari ...)
    │   └── Api/               # REST API controller'ları
    ├── Data/                  # DbContext, roller, örnek veriler (SeedData)
    ├── DTOs/                  # API veri transfer nesneleri
    ├── Helpers/               # Görünüm yardımcıları
    ├── Mcp/                   # MCP araçları ve MCP anahtar kimlik doğrulaması
    ├── Migrations/            # EF Core migration'ları
    ├── Models/                # Entity sınıfları
    ├── Services/              # İş kuralları (MVC, API ve MCP ortak kullanır)
    ├── ViewModels/
    ├── Views/
    └── wwwroot/               # CSS, JS, kütüphaneler
```
