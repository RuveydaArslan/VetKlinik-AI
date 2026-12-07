using VetKlinik.Models;

namespace VetKlinik.ViewModels
{
    // Ana sayfada gösterilen klinik, hizmet ve hekim bilgileri
    public class AnaSayfaViewModel
    {
        public Clinic? Klinik { get; set; }
        public List<Service> Hizmetler { get; set; } = new();
        public List<Veterinarian> Hekimler { get; set; } = new();
    }
}
