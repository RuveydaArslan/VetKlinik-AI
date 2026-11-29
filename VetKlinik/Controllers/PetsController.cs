using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VetKlinik.Data;
using VetKlinik.Models;
using VetKlinik.Services;
using VetKlinik.ViewModels;

namespace VetKlinik.Controllers
{
    // Üye (hayvan sahibi): kendi evcil hayvanlarının CRUD işlemleri ve fotoğraf yükleme.
    // GÜVENLİK: Her action'da hayvan, giriş yapan kullanıcının Id'si ile birlikte aranır.
    // Başka bir üyenin hayvanının Id'si yazılırsa kayıt bulunamaz ve 404 (NotFound) döner.
    [Authorize(Roles = Roles.Uye)]
    public class PetsController : Controller
    {
        private const string FotografKlasoru = "pets";

        private readonly IPetService _petService;
        private readonly IFotografService _fotografService;

        public PetsController(IPetService petService, IFotografService fotografService)
        {
            _petService = petService;
            _fotografService = fotografService;
        }

        // Giriş yapan kullanıcının Id'si (çerezdeki kimlik bilgisinden)
        private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

        // GET: /Pets
        public async Task<IActionResult> Index()
        {
            return View(await _petService.GetByOwnerAsync(UserId));
        }

        // GET: /Pets/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var hayvan = await _petService.GetByIdAsync(id, UserId);
            if (hayvan == null)
                return NotFound(); // ya hiç yok ya da BAŞKASININ hayvanı

            return View(hayvan);
        }

        // GET: /Pets/Create
        public IActionResult Create()
        {
            return View(new PetFormViewModel { BirthDate = DateOnly.FromDateTime(DateTime.Today.AddYears(-1)) });
        }

        // POST: /Pets/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(PetFormViewModel vm)
        {
            if (!ModelState.IsValid)
                return View(vm);

            // Fotoğraf seçildiyse önce onu kaydet
            string? fotografYolu = null;
            if (vm.Fotograf != null)
            {
                var yukleme = await _fotografService.KaydetAsync(vm.Fotograf, FotografKlasoru);
                if (!yukleme.Basarili)
                {
                    ModelState.AddModelError(nameof(vm.Fotograf), yukleme.Mesaj);
                    return View(vm);
                }
                fotografYolu = yukleme.Veri;
            }

            var hayvan = new Pet
            {
                Name = vm.Name,
                Species = vm.Species,
                Breed = vm.Breed,
                BirthDate = vm.BirthDate,
                Weight = vm.Weight,
                PhotoPath = fotografYolu
            };

            // Sahip (OwnerId) servis içinde giriş yapan kullanıcı olarak atanır
            var sonuc = await _petService.CreateAsync(hayvan, UserId);
            if (!sonuc.Basarili)
            {
                _fotografService.Sil(fotografYolu); // kayıt olmadıysa yüklenen fotoğraf boşta kalmasın
                ModelState.AddModelError(string.Empty, sonuc.Mesaj);
                return View(vm);
            }

            TempData["Basari"] = sonuc.Mesaj;
            return RedirectToAction(nameof(Details), new { id = hayvan.Id });
        }

        // GET: /Pets/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var hayvan = await _petService.GetByIdAsync(id, UserId);
            if (hayvan == null)
                return NotFound();

            return View(new PetFormViewModel
            {
                Id = hayvan.Id,
                Name = hayvan.Name,
                Species = hayvan.Species,
                Breed = hayvan.Breed,
                BirthDate = hayvan.BirthDate,
                Weight = hayvan.Weight,
                MevcutFotograf = hayvan.PhotoPath
            });
        }

        // POST: /Pets/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, PetFormViewModel vm)
        {
            if (id != vm.Id)
                return BadRequest();

            // Sahiplik kontrolü POST'ta da yapılır (formu elle değiştirip başka Id göndermeye karşı)
            var mevcut = await _petService.GetByIdAsync(id, UserId);
            if (mevcut == null)
                return NotFound();

            vm.MevcutFotograf = mevcut.PhotoPath; // formdan gelen değere güvenmiyoruz
            var eskiFotograf = mevcut.PhotoPath;

            if (!ModelState.IsValid)
                return View(vm);

            string? yeniFotograf = null;
            if (vm.Fotograf != null)
            {
                var yukleme = await _fotografService.KaydetAsync(vm.Fotograf, FotografKlasoru);
                if (!yukleme.Basarili)
                {
                    ModelState.AddModelError(nameof(vm.Fotograf), yukleme.Mesaj);
                    return View(vm);
                }
                yeniFotograf = yukleme.Veri;
            }

            var hayvan = new Pet
            {
                Id = id,
                Name = vm.Name,
                Species = vm.Species,
                Breed = vm.Breed,
                BirthDate = vm.BirthDate,
                Weight = vm.Weight,
                PhotoPath = yeniFotograf // null ise servis eski fotoğrafı korur
            };

            var sonuc = await _petService.UpdateAsync(hayvan, UserId);
            if (!sonuc.Basarili)
            {
                _fotografService.Sil(yeniFotograf);
                ModelState.AddModelError(string.Empty, sonuc.Mesaj);
                return View(vm);
            }

            // Yeni fotoğraf yüklendiyse eskisini diskten sil
            if (yeniFotograf != null)
                _fotografService.Sil(eskiFotograf);

            TempData["Basari"] = sonuc.Mesaj;
            return RedirectToAction(nameof(Details), new { id });
        }

        // GET: /Pets/Delete/5  -> onay sayfası
        public async Task<IActionResult> Delete(int id)
        {
            var hayvan = await _petService.GetByIdAsync(id, UserId);
            if (hayvan == null)
                return NotFound();

            return View(hayvan);
        }

        // POST: /Pets/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var hayvan = await _petService.GetByIdAsync(id, UserId);
            if (hayvan == null)
                return NotFound();

            var fotograf = hayvan.PhotoPath;
            var sonuc = await _petService.DeleteAsync(id, UserId);

            if (!sonuc.Basarili)
            {
                TempData["Hata"] = sonuc.Mesaj;
                return RedirectToAction(nameof(Details), new { id });
            }

            _fotografService.Sil(fotograf);
            TempData["Basari"] = sonuc.Mesaj;
            return RedirectToAction(nameof(Index));
        }
    }
}
