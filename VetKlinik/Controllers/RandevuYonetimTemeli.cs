using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using VetKlinik.Models;
using VetKlinik.Services;
using VetKlinik.ViewModels;

namespace VetKlinik.Controllers
{
    // Admin (/Admin/Appointments) ve Veteriner (/Vet/Appointments) randevu yönetiminin ORTAK kodu:
    // detay, onaylama, reddetme ve muayene notuyla tamamlama.
    // Fark: Admin tüm randevuları yönetir; veteriner sadece KENDİ randevularını.
    // Bu ayrımı AppointmentService yapar (admin parametresi), controller sadece bilgiyi iletir.
    public abstract class RandevuYonetimTemeli : Controller
    {
        protected const string Klasor = "~/Views/Shared/RandevuYonetimi/";
        protected readonly IAppointmentService _randevuService;

        protected RandevuYonetimTemeli(IAppointmentService randevuService)
        {
            _randevuService = randevuService;
        }

        protected abstract bool Admin { get; }   // alt sınıf belirler, kullanıcı değiştiremez
        protected string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

        // GET: .../Appointments/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var randevu = await _randevuService.GetByIdForStaffAsync(id, UserId, Admin);
            if (randevu == null)
                return NotFound(); // veteriner başka hekimin randevusunu göremez

            return View(Klasor + "Details.cshtml", randevu);
        }

        // POST: .../Appointments/Approve/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Approve(int id, string? donusUrl)
        {
            var sonuc = await _randevuService.ApproveAsync(id, UserId, Admin);
            TempData[sonuc.Basarili ? "Basari" : "Hata"] = sonuc.Mesaj;
            return GeriDon(donusUrl, id);
        }

        // GET: .../Appointments/Reject/5  -> red nedeni formu
        public async Task<IActionResult> Reject(int id)
        {
            var randevu = await _randevuService.GetByIdForStaffAsync(id, UserId, Admin);
            if (randevu == null)
                return NotFound();

            if (randevu.Status != AppointmentStatus.Bekliyor)
            {
                TempData["Hata"] = "Sadece 'Bekliyor' durumundaki randevular reddedilebilir.";
                return RedirectToAction(nameof(Details), new { id });
            }

            return View(Klasor + "Reddet.cshtml", randevu);
        }

        // POST: .../Appointments/Reject/5
        [HttpPost, ActionName("Reject")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RejectConfirmed(int id, string? neden)
        {
            if (neden?.Length > 300)
                neden = neden[..300];

            var sonuc = await _randevuService.RejectAsync(id, neden, UserId, Admin);
            TempData[sonuc.Basarili ? "Basari" : "Hata"] = sonuc.Mesaj;
            return RedirectToAction(nameof(Details), new { id });
        }

        // GET: .../Appointments/Complete/5  -> muayene notu formu
        public async Task<IActionResult> Complete(int id)
        {
            var randevu = await _randevuService.GetByIdForStaffAsync(id, UserId, Admin);
            if (randevu == null)
                return NotFound();

            var uygun = _randevuService.TamamlanabilirMi(randevu); // kural serviste
            if (!uygun.Basarili)
            {
                TempData["Hata"] = uygun.Mesaj;
                return RedirectToAction(nameof(Details), new { id });
            }

            return View(Klasor + "Tamamla.cshtml", new MuayeneNotuViewModel { AppointmentId = id, Randevu = randevu });
        }

        // POST: .../Appointments/Complete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Complete(int id, MuayeneNotuViewModel vm)
        {
            if (id != vm.AppointmentId)
                return BadRequest();

            if (ModelState.IsValid)
            {
                var not = new ExaminationNote
                {
                    Complaint = vm.Complaint,
                    Diagnosis = vm.Diagnosis,
                    Treatment = vm.Treatment,
                    Notes = vm.Notes
                };

                var sonuc = await _randevuService.CompleteAsync(id, not, UserId, Admin);
                if (sonuc.Basarili)
                {
                    TempData["Basari"] = sonuc.Mesaj;
                    return RedirectToAction(nameof(Details), new { id });
                }
                ModelState.AddModelError(string.Empty, sonuc.Mesaj);
            }

            vm.Randevu = await _randevuService.GetByIdForStaffAsync(id, UserId, Admin);
            if (vm.Randevu == null)
                return NotFound();

            return View(Klasor + "Tamamla.cshtml", vm);
        }

        // İşlemden sonra geldiği listeye dön (yalnızca kendi sitemizdeki adreslere: open redirect koruması)
        private IActionResult GeriDon(string? donusUrl, int id)
        {
            if (!string.IsNullOrEmpty(donusUrl) && Url.IsLocalUrl(donusUrl))
                return Redirect(donusUrl);

            return RedirectToAction(nameof(Details), new { id });
        }
    }
}
