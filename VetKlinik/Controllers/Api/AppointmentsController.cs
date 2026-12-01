using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VetKlinik.Data;
using VetKlinik.DTOs;
using VetKlinik.Services;

namespace VetKlinik.Controllers.Api
{
    // REST API: üyenin randevuları ve randevu oluşturma
    // NOT: Action adları (GetAppointment, CreateAppointment) MVC tarafındaki AppointmentsController'ın
    // action adlarından (Details, Create) farklı seçildi; aynı olsaydı asp-action="Create" linkleri /api/... adresine gidebilirdi.
    [ApiController]
    [Route("api/appointments")]
    [Produces("application/json")]
    [Authorize(Roles = Roles.Uye)]
    public class AppointmentsController : ControllerBase
    {
        private readonly IAppointmentService _randevuService;

        public AppointmentsController(IAppointmentService randevuService)
        {
            _randevuService = randevuService;
        }

        private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

        /// <summary>Giriş yapan üyenin randevuları (isteğe bağlı: sadece yaklaşanlar).</summary>
        // GET /api/appointments?yaklasan=true
        [HttpGet]
        [ProducesResponseType(typeof(List<AppointmentDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<List<AppointmentDto>>> GetMyAppointments(bool yaklasan = false)
        {
            var randevular = await _randevuService.GetForOwnerAsync(UserId, yaklasan);
            return Ok(randevular.Select(a => a.ToDto()).ToList());
        }

        /// <summary>Tek randevu (sadece kendi randevusu).</summary>
        // GET /api/appointments/5
        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(AppointmentDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(HataDto), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<AppointmentDto>> GetAppointment(int id)
        {
            var randevu = await _randevuService.GetByIdForOwnerAsync(id, UserId);
            if (randevu == null)
                return NotFound(new HataDto("Randevu bulunamadı."));

            return Ok(randevu.ToDto());
        }

        /// <summary>Yeni randevu talebi oluşturur ("Bekliyor" durumunda). Çakışma varsa nedenini açıklar.</summary>
        // POST /api/appointments
        // { "petId": 1, "veterinarianId": 1, "serviceId": 2, "startTime": "2026-12-05T14:00:00", "ownerNote": "..." }
        [HttpPost]
        [ProducesResponseType(typeof(AppointmentDto), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(HataDto), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<AppointmentDto>> CreateAppointment(AppointmentCreateDto dto)
        {
            // [ApiController] sayesinde dto geçersizse (ör. PetId yok) buraya hiç gelinmez, otomatik 400 döner.
            var sonuc = await _randevuService.CreateAsync(new RandevuTalebi
            {
                PetId = dto.PetId,
                VeterinarianId = dto.VeterinarianId,
                ServiceId = dto.ServiceId,
                StartTime = dto.StartTime!.Value,
                OwnerNote = dto.OwnerNote
            }, UserId);

            if (!sonuc.Basarili)
                return BadRequest(new HataDto(sonuc.Mesaj));   // 400: ör. "Vet. Hek. Ayşe Yılmaz 14:00–14:15 arası dolu."

            var randevu = await _randevuService.GetByIdForOwnerAsync(sonuc.Veri!.Id, UserId);

            // 201 Created + Location başlığı: /api/appointments/{id}
            return CreatedAtAction(nameof(GetAppointment), new { id = sonuc.Veri.Id }, randevu!.ToDto());
        }
    }
}
