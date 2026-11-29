using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using VetKlinik.Models;
using VetKlinik.Services;

namespace VetKlinik.Controllers
{
    // Üye tarafındaki (/Vaccinations) ve Veteriner tarafındaki (/Vet/Vaccinations) aşı controller'larının ORTAK kodu.
    // İki taraf arasındaki tek fark: "personel" bilgisi (tüm hayvanlara erişim) ve işlem sonrası dönülecek sayfa.
    // Kalıtım (inheritance) sayesinde aynı kodu iki kez yazmıyoruz.
    public abstract class AsiControllerTemeli : Controller
    {
        protected readonly IVaccinationService _asiService;

        protected AsiControllerTemeli(IVaccinationService asiService)
        {
            _asiService = asiService;
        }

        // Alt sınıflar doldurur
        protected abstract bool Personel { get; }                       // Veteriner tarafı: true, Üye tarafı: false
        protected abstract Task<Pet?> HayvaniGetirAsync(int petId);     // yetkiye göre hayvanı getirir (yoksa null)
        protected abstract string HayvanDetayUrl(int petId);            // işlem sonrası dönülecek adres

        protected string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

        // GET: .../Vaccinations/Create?petId=5
        public async Task<IActionResult> Create(int petId)
        {
            var hayvan = await HayvaniGetirAsync(petId);
            if (hayvan == null)
                return NotFound();

            SayfaBilgisi(hayvan, "Aşı Ekle");
            return View("~/Views/Shared/AsiForm.cshtml", new Vaccination
            {
                PetId = petId,
                DateGiven = DateOnly.FromDateTime(DateTime.Today)
            });
        }

        // POST: .../Vaccinations/Create?petId=5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("PetId,VaccineName,DateGiven,NextDoseDate,Notes")] Vaccination asi)
        {
            var hayvan = await HayvaniGetirAsync(asi.PetId);
            if (hayvan == null)
                return NotFound();

            if (ModelState.IsValid)
            {
                var sonuc = await _asiService.CreateAsync(asi, UserId, Personel);
                if (sonuc.Basarili)
                {
                    TempData["Basari"] = sonuc.Mesaj;
                    return Redirect(HayvanDetayUrl(asi.PetId));
                }
                ModelState.AddModelError(string.Empty, sonuc.Mesaj);
            }

            SayfaBilgisi(hayvan, "Aşı Ekle");
            return View("~/Views/Shared/AsiForm.cshtml", asi);
        }

        // GET: .../Vaccinations/Edit/12
        public async Task<IActionResult> Edit(int id)
        {
            var asi = await _asiService.GetByIdAsync(id, UserId, Personel);
            if (asi == null)
                return NotFound(); // üye başkasının hayvanının aşısına ulaşamaz

            SayfaBilgisi(asi.Pet!, "Aşı Kaydını Düzenle");
            return View("~/Views/Shared/AsiForm.cshtml", asi);
        }

        // POST: .../Vaccinations/Edit/12
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,PetId,VaccineName,DateGiven,NextDoseDate,Notes")] Vaccination asi)
        {
            if (id != asi.Id)
                return BadRequest();

            var mevcut = await _asiService.GetByIdAsync(id, UserId, Personel);
            if (mevcut == null)
                return NotFound();

            if (ModelState.IsValid)
            {
                var sonuc = await _asiService.UpdateAsync(asi, UserId, Personel);
                if (sonuc.Basarili)
                {
                    TempData["Basari"] = sonuc.Mesaj;
                    return Redirect(HayvanDetayUrl(mevcut.PetId));
                }
                ModelState.AddModelError(string.Empty, sonuc.Mesaj);
            }

            SayfaBilgisi(mevcut.Pet!, "Aşı Kaydını Düzenle");
            return View("~/Views/Shared/AsiForm.cshtml", asi);
        }

        // GET: .../Vaccinations/Delete/12  -> onay sayfası
        public async Task<IActionResult> Delete(int id)
        {
            var asi = await _asiService.GetByIdAsync(id, UserId, Personel);
            if (asi == null)
                return NotFound();

            SayfaBilgisi(asi.Pet!, "Aşı Kaydını Sil");
            return View("~/Views/Shared/AsiSil.cshtml", asi);
        }

        // POST: .../Vaccinations/Delete/12
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var asi = await _asiService.GetByIdAsync(id, UserId, Personel);
            if (asi == null)
                return NotFound();

            var petId = asi.PetId;
            var sonuc = await _asiService.DeleteAsync(id, UserId, Personel);
            TempData[sonuc.Basarili ? "Basari" : "Hata"] = sonuc.Mesaj;
            return Redirect(HayvanDetayUrl(petId));
        }

        // Ortak sayfanın başlığı, hayvan adı ve "geri dön" adresi
        private void SayfaBilgisi(Pet hayvan, string baslik)
        {
            ViewData["Title"] = baslik;
            ViewBag.HayvanAdi = hayvan.Name;
            ViewBag.GeriUrl = HayvanDetayUrl(hayvan.Id);
        }
    }
}
