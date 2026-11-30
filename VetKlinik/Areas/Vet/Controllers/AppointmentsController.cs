using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VetKlinik.Controllers;
using VetKlinik.Data;
using VetKlinik.Models;
using VetKlinik.Services;

namespace VetKlinik.Areas.Vet.Controllers
{
    // Veteriner: SADECE kendi randevularını görür, onaylar/reddeder ve muayene notu girer.
    [Area("Vet")]
    [Authorize(Roles = Roles.Veteriner)]
    public class AppointmentsController : RandevuYonetimTemeli
    {
        private readonly IVetService _vetService;

        public AppointmentsController(IAppointmentService randevuService, IVetService vetService) : base(randevuService)
        {
            _vetService = vetService;
        }

        protected override bool Admin => false;

        // GET: /Vet/Appointments?sekme=bekleyen
        public async Task<IActionResult> Index(string? sekme)
        {
            var hekim = await _vetService.GetByUserIdAsync(UserId);
            if (hekim == null)
                return View("~/Areas/Vet/Views/Dashboard/HekimKaydiYok.cshtml");

            // Bu hekimin tüm randevuları (servis zaten VeterinarianId ile filtreliyor)
            var tumu = await _randevuService.GetForVetAsync(hekim.Id);
            var simdi = DateTime.Now;
            var bugun = DateTime.Today;

            // Sekmeler
            var sekmeler = new Dictionary<string, List<Appointment>>
            {
                ["bekleyen"] = tumu.Where(a => a.Status == AppointmentStatus.Bekliyor).OrderBy(a => a.StartTime).ToList(),
                ["not"] = tumu.Where(a => a.Status == AppointmentStatus.Onaylandi && a.StartTime.Date <= bugun).OrderBy(a => a.StartTime).ToList(),
                ["bugun"] = tumu.Where(a => a.StartTime.Date == bugun).OrderBy(a => a.StartTime).ToList(),
                ["yaklasan"] = tumu.Where(a => a.Status == AppointmentStatus.Onaylandi && a.StartTime > simdi).OrderBy(a => a.StartTime).ToList(),
                ["tumu"] = tumu
            };

            sekme = sekme != null && sekmeler.ContainsKey(sekme) ? sekme : "bekleyen";
            ViewBag.Sekme = sekme;
            ViewBag.Sayilar = sekmeler.ToDictionary(s => s.Key, s => s.Value.Count);
            ViewBag.Hekim = hekim;

            return View(sekmeler[sekme]);
        }
    }
}
