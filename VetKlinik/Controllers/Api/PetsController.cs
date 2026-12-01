using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VetKlinik.Data;
using VetKlinik.DTOs;
using VetKlinik.Models;
using VetKlinik.Services;

namespace VetKlinik.Controllers.Api
{
    // REST API: evcil hayvanlar ve aşı takvimi
    // YETKİ: Üye sadece KENDİ hayvanlarını görür; Veteriner ve Admin tüm hayvanları görebilir.
    [ApiController]
    [Route("api/pets")]
    [Produces("application/json")]
    [Authorize]   // giriş yapılmamışsa 401
    public class PetsController : ControllerBase
    {
        private readonly IPetService _petService;

        public PetsController(IPetService petService)
        {
            _petService = petService;
        }

        private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        private bool Personel => User.IsInRole(Roles.Veteriner) || User.IsInRole(Roles.Admin);

        /// <summary>Giriş yapan üyenin evcil hayvanları.</summary>
        // GET /api/pets
        [HttpGet]
        [Authorize(Roles = Roles.Uye)]
        [ProducesResponseType(typeof(List<PetDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<List<PetDto>>> GetMyPets()
        {
            var hayvanlar = await _petService.GetByOwnerAsync(UserId);
            return Ok(hayvanlar.Select(p => p.ToDto()).ToList());
        }

        /// <summary>Bir evcil hayvanın aşı geçmişi ve yaklaşan aşıları.</summary>
        // GET /api/pets/1/vaccinations
        [HttpGet("{id:int}/vaccinations")]
        [ProducesResponseType(typeof(PetVaccinationsDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(HataDto), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<PetVaccinationsDto>> GetVaccinations(int id)
        {
            // Üye için sahiplik filtresi (OwnerId == userId) serviste uygulanır
            Pet? hayvan = Personel
                ? await _petService.GetByIdForStaffAsync(id)
                : await _petService.GetByIdAsync(id, UserId);

            if (hayvan == null)
                return NotFound(new HataDto("Evcil hayvan bulunamadı."));   // başkasının hayvanı da 404

            var bugun = DateOnly.FromDateTime(DateTime.Today);

            // LINQ ile filtreleme ve sıralama
            var sonuc = new PetVaccinationsDto
            {
                PetId = hayvan.Id,
                PetName = hayvan.Name,
                Geciken = hayvan.Vaccinations
                    .Where(v => v.NextDoseDate.HasValue && v.NextDoseDate.Value < bugun)
                    .OrderBy(v => v.NextDoseDate)
                    .Select(v => v.ToDto()).ToList(),
                Yaklasan = hayvan.Vaccinations
                    .Where(v => v.NextDoseDate.HasValue && v.NextDoseDate.Value >= bugun)
                    .OrderBy(v => v.NextDoseDate)
                    .Select(v => v.ToDto()).ToList(),
                Gecmis = hayvan.Vaccinations
                    .OrderByDescending(v => v.DateGiven)
                    .Select(v => v.ToDto()).ToList()
            };

            return Ok(sonuc);   // 200
        }
    }
}
