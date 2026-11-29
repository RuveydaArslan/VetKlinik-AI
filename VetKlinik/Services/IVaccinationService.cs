using VetKlinik.Models;

namespace VetKlinik.Services
{
    // Aşı kaydı iş kuralları.
    // YETKİ: "personel" = Veteriner veya Admin -> tüm hayvanların aşılarını yönetebilir.
    //        personel değilse (Üye)            -> sadece KENDİ hayvanlarının aşılarını yönetebilir.
    public interface IVaccinationService
    {
        Task<Vaccination?> GetByIdAsync(int id, string userId, bool personel);
        Task<IslemSonucu> CreateAsync(Vaccination asi, string userId, bool personel);
        Task<IslemSonucu> UpdateAsync(Vaccination asi, string userId, bool personel);
        Task<IslemSonucu> DeleteAsync(int id, string userId, bool personel);

        // Üyenin hayvanlarının geçmiş ve yaklaşan aşıları (MCP "asi_takvimi" aracı da kullanacak)
        Task<List<Vaccination>> GetForOwnerAsync(string userId, string? hayvanAdi = null);
    }
}
