using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace VetKlinik.ViewModels
{
    // Evcil hayvan ekleme/düzenleme formu.
    // Entity'de olmayan "yüklenen dosya" (IFormFile) alanı olduğu için ViewModel kullanıyoruz.
    // OwnerId formda YOK: sahip her zaman giriş yapan kullanıcıdır.
    public class PetFormViewModel : IValidatableObject
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Hayvanın adı zorunludur.")]
        [StringLength(50, ErrorMessage = "Ad en fazla 50 karakter olabilir.")]
        [Display(Name = "Adı")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Tür zorunludur.")]
        [StringLength(50, ErrorMessage = "Tür en fazla 50 karakter olabilir.")]
        [Display(Name = "Türü")]
        public string Species { get; set; } = string.Empty;

        [StringLength(50, ErrorMessage = "Irk en fazla 50 karakter olabilir.")]
        [Display(Name = "Irkı")]
        public string? Breed { get; set; }

        [Required(ErrorMessage = "Doğum tarihi zorunludur.")]
        [DataType(DataType.Date)]
        [Display(Name = "Doğum Tarihi")]
        public DateOnly BirthDate { get; set; }

        [Required(ErrorMessage = "Kilo zorunludur.")]
        [Range(0.01, 200, ErrorMessage = "Kilo 0,01 ile 200 kg arasında olmalıdır.")]
        [Display(Name = "Kilo (kg)")]
        public decimal Weight { get; set; }

        // Yeni yüklenen fotoğraf (isteğe bağlı)
        [Display(Name = "Fotoğraf")]
        public IFormFile? Fotograf { get; set; }

        // Düzenlemede mevcut fotoğrafı göstermek için (formdan gelen değere güvenilmez, controller doldurur)
        [ValidateNever]
        public string? MevcutFotograf { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            var bugun = DateOnly.FromDateTime(DateTime.Today);

            if (BirthDate > bugun)
                yield return new ValidationResult("Doğum tarihi bugünden sonra olamaz.", new[] { nameof(BirthDate) });

            if (BirthDate < bugun.AddYears(-60))
                yield return new ValidationResult("Geçerli bir doğum tarihi giriniz.", new[] { nameof(BirthDate) });
        }
    }
}
