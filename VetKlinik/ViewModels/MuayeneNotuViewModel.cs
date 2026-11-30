using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using VetKlinik.Models;

namespace VetKlinik.ViewModels
{
    // Randevuyu tamamlarken hekimin doldurduğu muayene notu formu
    public class MuayeneNotuViewModel
    {
        public int AppointmentId { get; set; }

        [StringLength(500, ErrorMessage = "Şikâyet en fazla 500 karakter olabilir.")]
        [Display(Name = "Şikâyet")]
        public string? Complaint { get; set; }

        [Required(ErrorMessage = "Teşhis zorunludur.")]
        [StringLength(500, ErrorMessage = "Teşhis en fazla 500 karakter olabilir.")]
        [Display(Name = "Teşhis")]
        public string Diagnosis { get; set; } = string.Empty;

        [StringLength(1000, ErrorMessage = "Tedavi en fazla 1000 karakter olabilir.")]
        [Display(Name = "Uygulanan Tedavi")]
        public string? Treatment { get; set; }

        [StringLength(2000, ErrorMessage = "Not en fazla 2000 karakter olabilir.")]
        [Display(Name = "Hekim Notu")]
        public string? Notes { get; set; }

        // Formun üstünde randevu bilgisini göstermek için
        [ValidateNever]
        public Appointment? Randevu { get; set; }
    }
}
