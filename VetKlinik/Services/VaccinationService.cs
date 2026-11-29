using Microsoft.EntityFrameworkCore;
using VetKlinik.Data;
using VetKlinik.Models;

namespace VetKlinik.Services
{
    public class VaccinationService : IVaccinationService
    {
        private readonly ApplicationDbContext _context;

        public VaccinationService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Vaccination?> GetByIdAsync(int id, string userId, bool personel)
        {
            var asi = await _context.Vaccinations
                .Include(v => v.Pet)
                .FirstOrDefaultAsync(v => v.Id == id);

            if (asi == null)
                return null;

            // Üye başka birinin hayvanına ait aşı kaydına ulaşamaz
            if (!personel && asi.Pet!.OwnerId != userId)
                return null;

            return asi;
        }

        public async Task<IslemSonucu> CreateAsync(Vaccination asi, string userId, bool personel)
        {
            if (!await HayvanaErisebilirMiAsync(asi.PetId, userId, personel))
                return IslemSonucu.Hata("Evcil hayvan bulunamadı.");

            var kontrol = KontrolEt(asi);
            if (!kontrol.Basarili)
                return kontrol;

            asi.VaccineName = asi.VaccineName.Trim();
            _context.Vaccinations.Add(asi);
            await _context.SaveChangesAsync();
            return IslemSonucu.Basari($"{asi.VaccineName} aşısı kaydedildi.");
        }

        public async Task<IslemSonucu> UpdateAsync(Vaccination asi, string userId, bool personel)
        {
            var mevcut = await GetByIdAsync(asi.Id, userId, personel);
            if (mevcut == null)
                return IslemSonucu.Hata("Aşı kaydı bulunamadı.");

            var kontrol = KontrolEt(asi);
            if (!kontrol.Basarili)
                return kontrol;

            // PetId bilerek güncellenmiyor: aşı kaydı başka bir hayvana taşınamaz
            mevcut.VaccineName = asi.VaccineName.Trim();
            mevcut.DateGiven = asi.DateGiven;
            mevcut.NextDoseDate = asi.NextDoseDate;
            mevcut.Notes = asi.Notes;

            await _context.SaveChangesAsync();
            return IslemSonucu.Basari($"{mevcut.VaccineName} aşı kaydı güncellendi.");
        }

        public async Task<IslemSonucu> DeleteAsync(int id, string userId, bool personel)
        {
            var mevcut = await GetByIdAsync(id, userId, personel);
            if (mevcut == null)
                return IslemSonucu.Hata("Aşı kaydı bulunamadı.");

            _context.Vaccinations.Remove(mevcut);
            await _context.SaveChangesAsync();
            return IslemSonucu.Basari($"{mevcut.VaccineName} aşı kaydı silindi.");
        }

        public Task<List<Vaccination>> GetForOwnerAsync(string userId, string? hayvanAdi = null)
        {
            var sorgu = _context.Vaccinations
                .AsNoTracking()
                .Include(v => v.Pet)
                .Where(v => v.Pet!.OwnerId == userId);   // sadece kendi hayvanları

            if (!string.IsNullOrWhiteSpace(hayvanAdi))
            {
                var ad = hayvanAdi.Trim();
                sorgu = sorgu.Where(v => v.Pet!.Name == ad);
            }

            return sorgu.OrderBy(v => v.Pet!.Name).ThenByDescending(v => v.DateGiven).ToListAsync();
        }

        // ---------------- Yardımcılar ----------------

        private Task<bool> HayvanaErisebilirMiAsync(int petId, string userId, bool personel)
        {
            return personel
                ? _context.Pets.AnyAsync(p => p.Id == petId)                          // personel: her hayvan
                : _context.Pets.AnyAsync(p => p.Id == petId && p.OwnerId == userId);  // üye: sadece kendi hayvanı
        }

        // MVC dışından (API/MCP) gelen veriler için de aynı kurallar
        private static IslemSonucu KontrolEt(Vaccination asi)
        {
            if (string.IsNullOrWhiteSpace(asi.VaccineName))
                return IslemSonucu.Hata("Aşı adı zorunludur.");

            if (asi.DateGiven > DateOnly.FromDateTime(DateTime.Today))
                return IslemSonucu.Hata("Aşının yapıldığı tarih bugünden sonra olamaz.");

            if (asi.NextDoseDate.HasValue && asi.NextDoseDate.Value <= asi.DateGiven)
                return IslemSonucu.Hata("Sonraki doz tarihi, aşının yapıldığı tarihten sonra olmalıdır.");

            return IslemSonucu.Basari();
        }
    }
}
