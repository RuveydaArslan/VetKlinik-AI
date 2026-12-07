using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using VetKlinik.Models;
using VetKlinik.Services;
using VetKlinik.ViewModels;

namespace VetKlinik.Controllers
{
    public class HomeController : Controller
    {
        private readonly IClinicService _clinicService;
        private readonly IServiceCatalogService _hizmetService;
        private readonly IVetService _vetService;

        public HomeController(IClinicService clinicService, IServiceCatalogService hizmetService, IVetService vetService)
        {
            _clinicService = clinicService;
            _hizmetService = hizmetService;
            _vetService = vetService;
        }

        // Herkese açık ana sayfa: klinik, hizmetler (süre/ücret), hekimler ve çalışma saatleri
        public async Task<IActionResult> Index()
        {
            var vm = new AnaSayfaViewModel
            {
                Klinik = (await _clinicService.GetAllAsync()).FirstOrDefault(),
                Hizmetler = await _hizmetService.GetAllAsync(sadeceAktif: true),
                Hekimler = await _vetService.GetAllAsync(sadeceAktif: true)
            };
            return View(vm);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        // Hata kodları için Türkçe sayfa (404 Sayfa bulunamadı, 403, 500 ...)
        // Program.cs: UseStatusCodePagesWithReExecute("/Home/Durum/{0}")
        [Route("/Home/Durum/{kod:int}")]
        public IActionResult Durum(int kod)
        {
            ViewBag.Kod = kod;
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
