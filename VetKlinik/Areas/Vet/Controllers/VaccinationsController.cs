using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VetKlinik.Controllers;
using VetKlinik.Data;
using VetKlinik.Models;
using VetKlinik.Services;

namespace VetKlinik.Areas.Vet.Controllers
{
    // VETERİNER tarafı aşı işlemleri: /Vet/Vaccinations/...
    // Veteriner tüm hayvanlara aşı ekleyebilir.
    [Area("Vet")]
    [Authorize(Roles = Roles.Veteriner)]
    public class VaccinationsController : AsiControllerTemeli
    {
        private readonly IPetService _petService;

        public VaccinationsController(IVaccinationService asiService, IPetService petService) : base(asiService)
        {
            _petService = petService;
        }

        protected override bool Personel => true;

        protected override Task<Pet?> HayvaniGetirAsync(int petId) => _petService.GetByIdForStaffAsync(petId);

        protected override string HayvanDetayUrl(int petId) =>
            Url.Action("Details", "Pets", new { area = "Vet", id = petId })!;
    }
}
