using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VetKlinik.DTOs;
using VetKlinik.Services;

namespace VetKlinik.Controllers.Api
{
    // REST API: veteriner hekimler ve uygun saatler
    [ApiController]                 // otomatik model doğrulama (geçersizse 400), [FromBody] çıkarımı vb.
    [Route("api/vets")]
    [Produces("application/json")]
    public class VetsController : ControllerBase   // ControllerBase: View desteği olmayan, API'ye özel temel sınıf
    {
        private readonly IVetService _vetService;
        private readonly IAppointmentService _randevuService;
        private readonly IServiceCatalogService _hizmetService;

        public VetsController(IVetService vetService, IAppointmentService randevuService, IServiceCatalogService hizmetService)
        {
            _vetService = vetService;
            _randevuService = randevuService;
            _hizmetService = hizmetService;
        }

        /// <summary>Tüm veteriner hekimleri listeler. İsteğe bağlı filtreler: uzmanlık adı, hizmet, sadece aktif.</summary>
        // GET /api/vets?uzmanlik=Cerrahi&hizmetId=3&sadeceAktif=true
        [HttpGet]
        [AllowAnonymous]   // hekim listesi herkese açık bilgi
        [ProducesResponseType(typeof(List<VetDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<List<VetDto>>> GetAll(string? uzmanlik, int? hizmetId, bool sadeceAktif = true)
        {
            var hekimler = await _vetService.SearchAsync(uzmanlik, hizmetId, sadeceAktif);
            return Ok(hekimler.Select(v => v.ToDto()).ToList());                       // 200
        }

        /// <summary>Tek bir hekim.</summary>
        // GET /api/vets/2
        [HttpGet("{id:int}")]
        [AllowAnonymous]
        [ProducesResponseType(typeof(VetDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(HataDto), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<VetDto>> GetVet(int id)
        {
            var hekim = await _vetService.GetByIdAsync(id);
            if (hekim == null)
                return NotFound(new HataDto("Veteriner bulunamadı."));                // 404

            return Ok(hekim.ToDto());                                                  // 200
        }

        /// <summary>Belirli bir tarihte, seçilen hizmet için uygun hekimleri ve boş saatlerini getirir.</summary>
        // GET /api/vets/available?serviceId=1&date=2026-12-05
        [HttpGet("available")]
        [Authorize]
        [ProducesResponseType(typeof(List<AvailableVetDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(HataDto), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(HataDto), StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<ActionResult<List<AvailableVetDto>>> GetAvailable(int? serviceId, DateOnly? date)
        {
            if (serviceId == null || date == null)
                return BadRequest(new HataDto("serviceId ve date (yyyy-MM-dd) parametreleri zorunludur."));   // 400

            if (date.Value < DateOnly.FromDateTime(DateTime.Today))
                return BadRequest(new HataDto("Geçmiş bir tarih için uygun saat sorgulanamaz."));            // 400

            var hizmet = await _hizmetService.GetByIdAsync(serviceId.Value);
            if (hizmet == null || !hizmet.IsActive)
                return NotFound(new HataDto("Hizmet bulunamadı veya aktif değil."));                         // 404

            var sonuc = await _randevuService.GetAvailableSlotsAsync(serviceId.Value, date.Value);
            return Ok(sonuc.Select(h => h.ToDto()).ToList());                                             // 200
        }

        /// <summary>Takvim için: verilen ayın her günündeki boş randevu saati sayısı (bugün ile 60 gün sonrası arası seçilebilir).</summary>
        // GET /api/vets/available-days?serviceId=1&year=2026&month=12
        [HttpGet("available-days")]
        [Authorize]
        [ProducesResponseType(typeof(List<AvailableDayDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(HataDto), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<List<AvailableDayDto>>> GetAvailableDays(int? serviceId, int? year, int? month)
        {
            if (serviceId == null || year == null || month == null || month < 1 || month > 12)
                return BadRequest(new HataDto("serviceId, year ve month (1-12) parametreleri zorunludur."));

            var bugun = DateOnly.FromDateTime(DateTime.Today);
            var sonGun = bugun.AddDays(60);

            var gunler = await _randevuService.GetMonthlyAvailabilityAsync(serviceId.Value, year.Value, month.Value);
            return Ok(gunler.Select(g => new AvailableDayDto
            {
                Tarih = g.Key,
                Secilebilir = g.Key >= bugun && g.Key <= sonGun,
                BosSaat = (g.Key < bugun || g.Key > sonGun) ? 0 : g.Value
            }).ToList());
        }
    }
}
