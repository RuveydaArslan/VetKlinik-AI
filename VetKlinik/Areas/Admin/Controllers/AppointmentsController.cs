using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using VetKlinik.Controllers;
using VetKlinik.Data;
using VetKlinik.Services;

namespace VetKlinik.Areas.Admin.Controllers
{
    // Admin: TÜM randevuları filtreleyerek listeler, onaylar/reddeder, gerekirse muayene notuyla tamamlar.
    [Area("Admin")]
    [Authorize(Roles = Roles.Admin)]
    public class AppointmentsController : RandevuYonetimTemeli
    {
        private readonly IVetService _vetService;

        public AppointmentsController(IAppointmentService randevuService, IVetService vetService) : base(randevuService)
        {
            _vetService = vetService;
        }

        protected override bool Admin => true;

        // GET: /Admin/Appointments?Durum=Bekliyor&VeterinarianId=2&Baslangic=2026-12-01&Bitis=2026-12-31&Arama=pamuk
        public async Task<IActionResult> Index([FromQuery] RandevuFiltresi filtre)
        {
            ViewBag.Filtre = filtre;
            ViewBag.Hekimler = new SelectList(await _vetService.GetAllAsync(), "Id", "FullName", filtre.VeterinarianId);
            return View(await _randevuService.SearchAsync(filtre));
        }
    }
}
