namespace VetKlinik.DTOs
{
    public class VaccinationDto
    {
        public int Id { get; set; }
        public string VaccineName { get; set; } = string.Empty;
        public DateOnly DateGiven { get; set; }
        public DateOnly? NextDoseDate { get; set; }
        public string Durum { get; set; } = string.Empty;   // Gecikti / Yaklaşıyor / Güncel / Tek doz
        public int? KalanGun { get; set; }                  // sonraki doza kaç gün var (negatifse gecikmiş)
        public string? Notes { get; set; }
    }

    // GET /api/pets/{id}/vaccinations cevabı: geçmiş ve yaklaşan aşılar ayrı ayrı
    public class PetVaccinationsDto
    {
        public int PetId { get; set; }
        public string PetName { get; set; } = string.Empty;
        public List<VaccinationDto> Geciken { get; set; } = new();   // sonraki doz tarihi geçmiş
        public List<VaccinationDto> Yaklasan { get; set; } = new();  // sonraki doz bugün veya ileride
        public List<VaccinationDto> Gecmis { get; set; } = new();    // yapılmış tüm aşılar (en yeni önce)
    }
}
