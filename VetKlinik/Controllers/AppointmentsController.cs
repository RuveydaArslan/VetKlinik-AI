using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using VetKlinik.Data;
using VetKlinik.Services;
using VetKlinik.ViewModels;

namespace VetKlinik.Controllers
{
    // ÜYE: randevu alma, randevularım, randevu detayı ve iptal.
    // Bütün kurallar (müsaitlik, çakışma, sahiplik...) AppointmentService içinde; burada sadece çağrılıyor.
    [Authorize(Roles = Roles.Uye)]
    public class AppointmentsController : Controller
    {
        private readonly IAppointmentService _randevuService;
        private readonly IPetService _petService;
        private readonly IServiceCatalogService _hizmetService;

        public AppointmentsController(IAppointmentService randevuService, IPetService petService,
                                      IServiceCatalogService hizmetService)
        {
            _randevuService = randevuService;
            _petService = petService;
            _hizmetService = hizmetService;
        }

        private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

        // GET: /Appointments  ("Randevularım")
        public async Task<IActionResult> Index()
        {
            return View(await _randevuService.GetForOwnerAsync(UserId));
        }

        // GET: /Appointments/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var randevu = await _randevuService.GetByIdForOwnerAsync(id, UserId);
            if (randevu == null)
                return NotFound(); // başkasının randevusu da 404

            return View(randevu);
        }

        // GET: /Appointments/Create?petId=3   (hayvan detayından gelinirse hayvan önceden seçili)
        public async Task<IActionResult> Create(int? petId, int? serviceId)
        {
            // Tarih takvimden seçilir (önceden seçili gelmez)
            var vm = new RandevuAlViewModel { PetId = petId, ServiceId = serviceId };
            await FormHazirlaAsync(vm);
            return View(vm);
        }

        // POST: /Appointments/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(RandevuAlViewModel vm)
        {
            if (ModelState.IsValid)
            {
                var talep = new RandevuTalebi
                {
                    PetId = vm.PetId!.Value,
                    ServiceId = vm.ServiceId!.Value,
                    VeterinarianId = vm.VeterinarianId!.Value,
                    StartTime = vm.Tarih!.Value.ToDateTime(vm.Saat!.Value),
                    OwnerNote = vm.OwnerNote
                };

                // Kayıttan hemen önce TÜM kurallar sunucuda tekrar kontrol edilir.
                // (Kullanıcı sayfayı açtıktan sonra başka biri aynı saati almış olabilir.)
                var sonuc = await _randevuService.CreateAsync(talep, UserId);
                if (sonuc.Basarili)
                {
                    TempData["Basari"] = sonuc.Mesaj;
                    return RedirectToAction(nameof(Details), new { id = sonuc.Veri!.Id });
                }

                // Ör. "Vet. Hek. Ayşe Yılmaz 14:00–14:15 arası dolu." -> ortadaki bildirim kutucuğunda görünür
                ModelState.AddModelError(string.Empty, sonuc.Mesaj);
            }

            await FormHazirlaAsync(vm);
            return View(vm);
        }

        // GET: /Appointments/UygunSaatler?serviceId=1&tarih=2026-12-05
        // jQuery AJAX ile çağrılır; seçilen gün ve hizmet için boş hekim/saatleri JSON olarak döner.
        [HttpGet]
        public async Task<IActionResult> UygunSaatler(int serviceId, DateOnly tarih)
        {
            var hekimler = await _randevuService.GetAvailableSlotsAsync(serviceId, tarih);

            return Json(hekimler.Select(h => new
            {
                veterinarianId = h.VeterinarianId,
                hekimAdi = h.HekimAdi,
                saatler = h.BosSaatler.Select(s => s.ToString("HH:mm"))
            }));
        }

        // GET: /Appointments/GunlukUygunluk?serviceId=1&yil=2026&ay=12
        // Takvim için jQuery AJAX ile çağrılır: ayın her günü için boş randevu saati sayısı.
        // Randevu alınabilecek pencere: bugün ile 60 gün sonrası arası.
        [HttpGet]
        public async Task<IActionResult> GunlukUygunluk(int serviceId, int yil, int ay)
        {
            var bugun = DateOnly.FromDateTime(DateTime.Today);
            var sonGun = bugun.AddDays(60);

            var gunler = await _randevuService.GetMonthlyAvailabilityAsync(serviceId, yil, ay);

            return Json(gunler.Select(g => new
            {
                tarih = g.Key.ToString("yyyy-MM-dd"),
                bosSaat = (g.Key < bugun || g.Key > sonGun) ? 0 : g.Value,
                secilebilir = g.Key >= bugun && g.Key <= sonGun
            }));
        }

        // GET: /Appointments/Iptal/5  -> onay sayfası
        public async Task<IActionResult> Iptal(int id)
        {
            var randevu = await _randevuService.GetByIdForOwnerAsync(id, UserId);
            if (randevu == null)
                return NotFound();

            return View(randevu);
        }

        // POST: /Appointments/Iptal/5
        [HttpPost, ActionName("Iptal")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> IptalOnayla(int id)
        {
            var sonuc = await _randevuService.CancelAsync(id, UserId);
            TempData[sonuc.Basarili ? "Basari" : "Hata"] = sonuc.Mesaj;
            return RedirectToAction(nameof(Details), new { id });
        }

        // Formun açılır listeleri: sadece KENDİ hayvanları ve aktif hizmetler
        private async Task FormHazirlaAsync(RandevuAlViewModel vm)
        {
            vm.Hayvanlar = new SelectList(await _petService.GetByOwnerAsync(UserId), "Id", "Name", vm.PetId);
            vm.Hizmetler = await _hizmetService.GetAllAsync(sadeceAktif: true);
        }
    }
}
