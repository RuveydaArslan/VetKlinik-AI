using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.AspNetCore.Mvc.Rendering;
using VetKlinik.Models;

namespace VetKlinik.ViewModels
{
    // Randevu alma formu.
    // Akış: hayvan -> hizmet -> tarih -> (AJAX ile gelen listeden) hekim + saat -> not -> kaydet
    // Alanlar nullable (int?) yapıldı: seçilmeyen alanlar için İngilizce bağlama hatası yerine
    // aşağıdaki Türkçe [Required] mesajları gösterilsin diye.
    public class RandevuAlViewModel
    {
        [Required(ErrorMessage = "Lütfen bir evcil hayvan seçin.")]
        [Display(Name = "Evcil Hayvan")]
        public int? PetId { get; set; }

        [Required(ErrorMessage = "Lütfen bir hizmet seçin.")]
        [Display(Name = "Hizmet")]
        public int? ServiceId { get; set; }

        [Required(ErrorMessage = "Lütfen bir tarih seçin.")]
        [DataType(DataType.Date)]
        [Display(Name = "Tarih")]
        public DateOnly? Tarih { get; set; }

        // Bu ikisi gizli alan: kullanıcı uygun saat butonlarından birine tıklayınca JavaScript doldurur
        [Required(ErrorMessage = "Lütfen uygun saatlerden birini seçin.")]
        public int? VeterinarianId { get; set; }

        [Required(ErrorMessage = "Lütfen uygun saatlerden birini seçin.")]
        public TimeOnly? Saat { get; set; }

        [StringLength(500, ErrorMessage = "Not en fazla 500 karakter olabilir.")]
        [Display(Name = "Notunuz (isteğe bağlı)")]
        public string? OwnerNote { get; set; }

        // ---- Sadece ekranı çizmek için ----
        [ValidateNever] public SelectList? Hayvanlar { get; set; }
        [ValidateNever] public List<Service> Hizmetler { get; set; } = new();
    }
}
