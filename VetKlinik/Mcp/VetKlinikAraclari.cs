using System.ComponentModel;
using System.Globalization;
using System.Security.Claims;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Unicode;
using Microsoft.AspNetCore.Http;
using ModelContextProtocol.Server;
using VetKlinik.DTOs;
using VetKlinik.Models;
using VetKlinik.Services;

namespace VetKlinik.Mcp
{
    // =====================================================================================
    // MCP (Model Context Protocol) ARAÇLARI
    // Bir yapay zekâ asistanı (Claude Desktop, VS Code, MCP Inspector ...) bu metotları
    // "araç" (tool) olarak görür ve kullanıcının sorusuna göre çağırır.
    //   Kullanıcı: "Pamuk'un bir sonraki aşısı ne zaman?"
    //   Asistan  : asi_takvimi(hayvanAdi: "Pamuk") aracını çağırır -> cevabı bu uygulamadan alır.
    //
    // ÖNEMLİ: Araçlar KENDİ İŞ KURALINI YAZMAZ. MVC sayfaları ve REST API ile aynı servisleri
    // (AppointmentService, PetService ...) çağırır. Çakışma kontrolü, sahiplik kontrolü vb. tek yerde.
    // =====================================================================================
    [McpServerToolType]
    public class VetKlinikAraclari
    {
        private readonly IServiceCatalogService _hizmetService;
        private readonly IAppointmentService _randevuService;
        private readonly IPetService _petService;
        private readonly IVaccinationService _asiService;
        private readonly IHttpContextAccessor _httpContextAccessor; // isteği yapan kullanıcıyı (HttpContext.User) okumak için

        // Servisler, MVC controller'larında olduğu gibi Dependency Injection ile gelir
        public VetKlinikAraclari(IServiceCatalogService hizmetService, IAppointmentService randevuService,
                                 IPetService petService, IVaccinationService asiService,
                                 IHttpContextAccessor httpContextAccessor)
        {
            _hizmetService = hizmetService;
            _randevuService = randevuService;
            _petService = petService;
            _asiService = asiService;
            _httpContextAccessor = httpContextAccessor;
        }

        // ---------------------------------------------------------------------------------
        // 1) hizmetleri_listele : asistanın hizmet Id'lerini öğrenmesi için (okuma)
        // ---------------------------------------------------------------------------------
        [McpServerTool(Name = "hizmetleri_listele", Title = "Klinik hizmetlerini listele", ReadOnly = true)]
        [Description("Klinikte sunulan aktif hizmetleri (muayene, aşı, kısırlaştırma, diş temizliği, tıraş ve bakım vb.) " +
                     "Id, süre (dakika) ve ücretleriyle listeler. Diğer araçlarda gereken hizmetId değerleri buradan alınır.")]
        public async Task<string> HizmetleriListele()
        {
            var hizmetler = await _hizmetService.GetAllAsync(sadeceAktif: true);
            return Json(hizmetler.Select(h => new
            {
                hizmetId = h.Id,
                ad = h.Name,
                sureDakika = h.DurationMinutes,
                ucretTL = h.Price,
                klinik = h.Clinic?.Name
            }));
        }

        // ---------------------------------------------------------------------------------
        // 2) uygun_saatler(hizmetId, tarih) : o gün boş olan hekim ve saatler (okuma)
        // ---------------------------------------------------------------------------------
        [McpServerTool(Name = "uygun_saatler", Title = "Uygun randevu saatleri", ReadOnly = true)]
        [Description("Seçilen hizmet için verilen tarihte boş olan veteriner hekimleri ve başlangıç saatlerini listeler. " +
                     "Hekimin müsaitlik saatleri, kliniğin çalışma saatleri, hizmet süresi ve mevcut randevular hesaba katılır.")]
        public async Task<string> UygunSaatler(
            [Description("Hizmetin Id'si (hizmetleri_listele aracından alınır).")] int hizmetId,
            [Description("Tarih, yyyy-MM-dd biçiminde (ör. 2026-12-10).")] string tarih)
        {
            if (!DateOnly.TryParseExact(tarih, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var gun))
                return Hata("Tarih yyyy-MM-dd biçiminde olmalıdır (ör. 2026-12-10).");

            if (gun < DateOnly.FromDateTime(DateTime.Today))
                return Hata("Geçmiş bir tarih için uygun saat sorgulanamaz.");

            var hizmet = await _hizmetService.GetByIdAsync(hizmetId);
            if (hizmet == null || !hizmet.IsActive)
                return Hata("Hizmet bulunamadı. Geçerli Id'ler için hizmetleri_listele aracını kullanın.");

            // Uygun saat hesabı: Gün 7'de yazılan AppointmentService (MVC ve REST API ile AYNI metot)
            var hekimler = await _randevuService.GetAvailableSlotsAsync(hizmetId, gun);

            return Json(new
            {
                hizmet = hizmet.Name,
                sureDakika = hizmet.DurationMinutes,
                ucretTL = hizmet.Price,
                tarih = gun.ToString("yyyy-MM-dd"),
                gun = gun.ToString("dddd", new CultureInfo("tr-TR")),
                hekimler = hekimler.Select(h => h.ToDto()),
                mesaj = hekimler.Any()
                    ? $"{hekimler.Count} hekimde toplam {hekimler.Sum(h => h.BosSaatler.Count)} boş saat var."
                    : "Bu tarihte uygun saat yok (klinik kapalı olabilir ya da tüm saatler dolu). Başka bir tarih deneyin."
            });
        }

        // ---------------------------------------------------------------------------------
        // 3) asi_takvimi(hayvanAdi) : kullanıcının hayvanının geçmiş ve yaklaşan aşıları (okuma)
        // ---------------------------------------------------------------------------------
        [McpServerTool(Name = "asi_takvimi", Title = "Aşı takvimi", ReadOnly = true)]
        [Description("Kullanıcının evcil hayvanının geçmiş, yaklaşan ve geciken aşılarını döner. " +
                     "\"Pamuk'un bir sonraki aşısı ne zaman?\" gibi sorular için kullanılır. Sadece giriş yapan kullanıcının hayvanları aranır.")]
        public async Task<string> AsiTakvimi(
            [Description("Evcil hayvanın adı (ör. Pamuk).")] string hayvanAdi)
        {
            var userId = KullaniciId();
            if (userId == null)
                return GirisGerekli();

            // Sahiplik filtresi serviste: sadece bu kullanıcının hayvanları aranır
            var hayvan = await _petService.GetByNameAsync(hayvanAdi, userId);
            if (hayvan == null)
                return Hata($"'{hayvanAdi}' adında bir evcil hayvanınız bulunamadı. Kayıtlı hayvanlarınız için hayvanlarim aracını kullanın.");

            var bugun = DateOnly.FromDateTime(DateTime.Today);
            var siradaki = hayvan.Vaccinations
                .Where(v => v.NextDoseDate.HasValue)
                .OrderBy(v => v.NextDoseDate)
                .FirstOrDefault(v => v.NextDoseDate!.Value >= bugun);
            var geciken = hayvan.Vaccinations
                .Where(v => v.NextDoseDate.HasValue && v.NextDoseDate.Value < bugun)
                .OrderBy(v => v.NextDoseDate).ToList();

            string ozet;
            if (siradaki != null)
            {
                var kalan = siradaki.NextDoseDate!.Value.DayNumber - bugun.DayNumber;
                ozet = $"{hayvan.Name} adlı hayvanın bir sonraki aşısı: {siradaki.VaccineName}, " +
                       $"{siradaki.NextDoseDate:dd.MM.yyyy} ({(kalan == 0 ? "bugün" : kalan + " gün sonra")}).";
            }
            else
            {
                ozet = $"{hayvan.Name} için planlanmış bir sonraki aşı yok.";
            }
            if (geciken.Any())
                ozet += $" Dikkat: {string.Join(", ", geciken.Select(g => g.VaccineName))} aşısının dozu gecikmiş.";

            return Json(new
            {
                hayvan = hayvan.Name,
                tur = hayvan.Species,
                ozet,
                geciken = geciken.Select(v => v.ToDto()),
                yaklasan = hayvan.Vaccinations.Where(v => v.NextDoseDate.HasValue && v.NextDoseDate.Value >= bugun)
                                              .OrderBy(v => v.NextDoseDate).Select(v => v.ToDto()),
                gecmis = hayvan.Vaccinations.OrderByDescending(v => v.DateGiven).Select(v => v.ToDto())
            });
        }

        // ---------------------------------------------------------------------------------
        // 4) randevu_olustur(...) : "Bekliyor" durumunda randevu oluşturur (VERİ YAZAN araç)
        // ---------------------------------------------------------------------------------
        [McpServerTool(Name = "randevu_olustur", Title = "Randevu oluştur", ReadOnly = false, Destructive = false, Idempotent = false)]
        [Description("Kullanıcının evcil hayvanı için \"Bekliyor\" durumunda randevu talebi oluşturur. " +
                     "Saat uygun değilse (hekim dolu, klinik kapalı, müsaitlik dışı vb.) nedenini açıklar. " +
                     "Önce uygun_saatler aracıyla boş bir saat seçilmesi önerilir.")]
        public async Task<string> RandevuOlustur(
            [Description("Evcil hayvanın adı (ör. Pamuk).")] string hayvanAdi,
            [Description("Hizmetin Id'si (hizmetleri_listele aracından).")] int hizmetId,
            [Description("Veteriner hekimin Id'si (uygun_saatler aracının cevabındaki veterinarianId).")] int hekimId,
            [Description("Randevu başlangıcı, yyyy-MM-ddTHH:mm biçiminde (ör. 2026-12-10T14:00).")] string tarihSaat,
            [Description("İsteğe bağlı not (ör. şikâyet).")] string? not = null)
        {
            var userId = KullaniciId();
            if (userId == null)
                return GirisGerekli();

            string[] bicimler = { "yyyy-MM-ddTHH:mm", "yyyy-MM-ddTHH:mm:ss", "yyyy-MM-dd HH:mm" };
            if (!DateTime.TryParseExact(tarihSaat, bicimler, CultureInfo.InvariantCulture, DateTimeStyles.None, out var baslangic))
                return Hata("tarihSaat yyyy-MM-ddTHH:mm biçiminde olmalıdır (ör. 2026-12-10T14:00).");

            var hayvan = await _petService.GetByNameAsync(hayvanAdi, userId);
            if (hayvan == null)
                return Hata($"'{hayvanAdi}' adında bir evcil hayvanınız bulunamadı.");

            // Tüm kurallar (sahiplik, hekim-hizmet, geçmiş tarih, klinik saati, müsaitlik, ÇAKIŞMA) serviste
            var sonuc = await _randevuService.CreateAsync(new RandevuTalebi
            {
                PetId = hayvan.Id,
                ServiceId = hizmetId,
                VeterinarianId = hekimId,
                StartTime = baslangic,
                OwnerNote = not
            }, userId);

            if (!sonuc.Basarili)
                return Hata(sonuc.Mesaj);   // ör. "Vet. Hek. Ayşe Yılmaz 14:00–14:15 arası dolu..."

            var randevu = await _randevuService.GetByIdForOwnerAsync(sonuc.Veri!.Id, userId);
            return Json(new
            {
                basarili = true,
                mesaj = sonuc.Mesaj,
                randevu = randevu!.ToDto()
            });
        }

        // ---------------------------------------------------------------------------------
        // 5) randevularim : kullanıcının randevuları (okuma)
        // ---------------------------------------------------------------------------------
        [McpServerTool(Name = "randevularim", Title = "Randevularım", ReadOnly = true)]
        [Description("Giriş yapan kullanıcının evcil hayvanlarına ait randevuları ve durumlarını (Bekliyor, Onaylandı, Tamamlandı ...) listeler.")]
        public async Task<string> Randevularim(
            [Description("true: sadece yaklaşan (bekleyen/onaylı) randevular, false: tümü.")] bool sadeceYaklasan = true)
        {
            var userId = KullaniciId();
            if (userId == null)
                return GirisGerekli();

            var randevular = await _randevuService.GetForOwnerAsync(userId, sadeceYaklasan);
            return Json(new
            {
                adet = randevular.Count,
                randevular = randevular.Select(a => a.ToDto())
            });
        }

        // ---------------------------------------------------------------------------------
        // 6) hayvanlarim : kullanıcının kayıtlı evcil hayvanları (okuma)
        // ---------------------------------------------------------------------------------
        [McpServerTool(Name = "hayvanlarim", Title = "Evcil hayvanlarım", ReadOnly = true)]
        [Description("Giriş yapan kullanıcının kayıtlı evcil hayvanlarını (ad, tür, ırk, yaş, kilo) listeler.")]
        public async Task<string> Hayvanlarim()
        {
            var userId = KullaniciId();
            if (userId == null)
                return GirisGerekli();

            var hayvanlar = await _petService.GetByOwnerAsync(userId);
            return Json(hayvanlar.Select(p => p.ToDto()));
        }

        // =================================================================================
        // Yardımcılar
        // =================================================================================

        // Yapay zekâya dönen cevap: okunaklı JSON (Türkçe karakterler kaçış koduna çevrilmeden)
        private static readonly JsonSerializerOptions JsonAyarlari = new()
        {
            WriteIndented = true,
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            Encoder = JavaScriptEncoder.Create(UnicodeRanges.All),
            Converters = { new System.Text.Json.Serialization.JsonStringEnumConverter() }
        };

        private static string Json(object veri) => JsonSerializer.Serialize(veri, JsonAyarlari);

        private static string Hata(string mesaj) => Json(new { basarili = false, mesaj });

        private static string GirisGerekli() =>
            Hata("Bu araç kullanıcıya özel veri döndürür; kimlik doğrulaması gerekli. MCP istemcisini kişisel MCP anahtarınızla bağlayın.");

        // İsteği yapan kullanıcının Id'si (kimlik doğrulanmamışsa null).
        // Kullanıcı bilgisi aracın parametresi DEĞİLDİR: yapay zekâ bunu dolduramaz/değiştiremez,
        // doğrudan HTTP isteğinin kimlik bilgisinden (HttpContext.User) okunur.
        private string? KullaniciId()
        {
            var kullanici = _httpContextAccessor.HttpContext?.User;
            return kullanici?.Identity?.IsAuthenticated == true
                ? kullanici.FindFirstValue(ClaimTypes.NameIdentifier)
                : null;
        }
    }
}
