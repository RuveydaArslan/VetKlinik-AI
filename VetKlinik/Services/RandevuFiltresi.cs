using System.ComponentModel.DataAnnotations;
using VetKlinik.Models;

namespace VetKlinik.Services
{
    // Admin > Randevular sayfasındaki filtre formu (adres çubuğundaki ?durum=...&hekim=... değerlerinden dolar)
    public class RandevuFiltresi
    {
        [Display(Name = "Durum")]
        public AppointmentStatus? Durum { get; set; }

        [Display(Name = "Veteriner")]
        public int? VeterinarianId { get; set; }

        [Display(Name = "Başlangıç")]
        public DateOnly? Baslangic { get; set; }

        [Display(Name = "Bitiş")]
        public DateOnly? Bitis { get; set; }

        [Display(Name = "Ara")]
        public string? Arama { get; set; }   // hayvan adı, sahip adı veya e-postası
    }
}
