using System.ComponentModel.DataAnnotations;
using VetKlinik.Models;

namespace VetKlinik.DTOs
{
    public class AppointmentDto
    {
        public int Id { get; set; }
        public int PetId { get; set; }
        public string PetName { get; set; } = string.Empty;
        public string ServiceName { get; set; } = string.Empty;
        public string VeterinarianName { get; set; } = string.Empty;
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public int DurationMinutes { get; set; }
        public decimal Price { get; set; }
        public AppointmentStatus Status { get; set; }
        public string? OwnerNote { get; set; }
        public string? RejectionReason { get; set; }
    }

    // POST /api/appointments isteğinin gövdesi
    public class AppointmentCreateDto
    {
        [Required(ErrorMessage = "PetId zorunludur.")]
        [Range(1, int.MaxValue, ErrorMessage = "Geçerli bir PetId giriniz.")]
        public int PetId { get; set; }

        [Required(ErrorMessage = "VeterinarianId zorunludur.")]
        [Range(1, int.MaxValue, ErrorMessage = "Geçerli bir VeterinarianId giriniz.")]
        public int VeterinarianId { get; set; }

        [Required(ErrorMessage = "ServiceId zorunludur.")]
        [Range(1, int.MaxValue, ErrorMessage = "Geçerli bir ServiceId giriniz.")]
        public int ServiceId { get; set; }

        [Required(ErrorMessage = "StartTime zorunludur (ör. 2026-12-05T14:00:00).")]
        public DateTime? StartTime { get; set; }

        [StringLength(500, ErrorMessage = "Not en fazla 500 karakter olabilir.")]
        public string? OwnerNote { get; set; }
    }
}
