using VetKlinik.Helpers;
using VetKlinik.Models;
using VetKlinik.Services;

namespace VetKlinik.DTOs
{
    // Entity -> DTO dönüşümleri tek yerde (extension method)
    public static class DtoDonusumleri
    {
        public static VetDto ToDto(this Veterinarian v) => new()
        {
            Id = v.Id,
            FullName = v.FullName,
            Title = v.Title,
            ClinicName = v.Clinic?.Name ?? string.Empty,
            IsActive = v.IsActive,
            Specialties = v.Specialties.Select(s => s.Name).OrderBy(n => n).ToList(),
            Services = v.Services.Select(s => s.Name).OrderBy(n => n).ToList()
        };

        public static AvailableVetDto ToDto(this HekimUygunSaatleri h) => new()
        {
            VeterinarianId = h.VeterinarianId,
            HekimAdi = h.HekimAdi,
            Saatler = h.BosSaatler.Select(s => s.ToString("HH:mm")).ToList()
        };

        public static PetDto ToDto(this Pet p) => new()
        {
            Id = p.Id,
            Name = p.Name,
            Species = p.Species,
            Breed = p.Breed,
            BirthDate = p.BirthDate,
            Yas = GorunumYardimcilari.Yas(p.BirthDate),
            Weight = p.Weight,
            PhotoUrl = p.PhotoPath
        };

        public static VaccinationDto ToDto(this Vaccination v)
        {
            var bugun = DateOnly.FromDateTime(DateTime.Today);
            return new VaccinationDto
            {
                Id = v.Id,
                VaccineName = v.VaccineName,
                DateGiven = v.DateGiven,
                NextDoseDate = v.NextDoseDate,
                Durum = v.AsiDurumu().Metin,
                KalanGun = v.NextDoseDate.HasValue ? v.NextDoseDate.Value.DayNumber - bugun.DayNumber : null,
                Notes = v.Notes
            };
        }

        public static AppointmentDto ToDto(this Appointment a) => new()
        {
            Id = a.Id,
            PetId = a.PetId,
            PetName = a.Pet?.Name ?? string.Empty,
            ServiceName = a.Service?.Name ?? string.Empty,
            VeterinarianName = $"{a.Veterinarian?.Title} {a.Veterinarian?.FullName}".Trim(),
            StartTime = a.StartTime,
            EndTime = a.EndTime,
            DurationMinutes = a.DurationMinutes,
            Price = a.Price,
            Status = a.Status,
            OwnerNote = a.OwnerNote,
            RejectionReason = a.RejectionReason
        };
    }
}
