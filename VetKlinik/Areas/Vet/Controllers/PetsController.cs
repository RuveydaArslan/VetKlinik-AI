using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VetKlinik.Data;
using VetKlinik.Services;

namespace VetKlinik.Areas.Vet.Controllers
{
    // Veteriner: kliniğe kayıtlı tüm evcil hayvanları (hastaları) görüntüleme ve arama
    [Area("Vet")]
    [Authorize(Roles = Roles.Veteriner)]
    public class PetsController : Controller
    {
        private readonly IPetService _petService;

        public PetsController(IPetService petService)
        {
            _petService = petService;
        }

        // GET: /Vet/Pets?arama=pamuk
        public async Task<IActionResult> Index(string? arama)
        {
            ViewBag.Arama = arama;
            return View(await _petService.GetAllAsync(arama));
        }

        // GET: /Vet/Pets/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var hayvan = await _petService.GetByIdForStaffAsync(id);
            if (hayvan == null)
                return NotFound();

            return View(hayvan);
        }
    }
}
