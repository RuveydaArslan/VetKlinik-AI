using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;   // Url.Action(...) uzantı metodu bu namespace'te
using VetKlinik.Data;
using VetKlinik.Models;
using VetKlinik.Services;

namespace VetKlinik.Controllers
{
    // ÜYE tarafı aşı işlemleri: /Vaccinations/...
    // Üye yalnızca KENDİ hayvanlarının aşılarını ekleyip düzenleyebilir.
    [Authorize(Roles = Roles.Uye)]
    public class VaccinationsController : AsiControllerTemeli
    {
        private readonly IPetService _petService;

        public VaccinationsController(IVaccinationService asiService, IPetService petService) : base(asiService)
        {
            _petService = petService;
        }

        protected override bool Personel => false;

        // OwnerId == giriş yapan kullanıcı olmayan hayvan null döner -> 404
        protected override Task<Pet?> HayvaniGetirAsync(int petId) => _petService.GetByIdAsync(petId, UserId);

        protected override string HayvanDetayUrl(int petId) =>
            Url.Action("Details", "Pets", new { area = "", id = petId })!;
    }
}
