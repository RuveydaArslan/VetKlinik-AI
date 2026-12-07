using System.Security.Cryptography;
using System.Text;
using Microsoft.EntityFrameworkCore;
using VetKlinik.Data;
using VetKlinik.Models;

namespace VetKlinik.Services
{
    public class McpAnahtarService : IMcpAnahtarService
    {
        private const string AnahtarOnEki = "vk_";       // VetKlinik anahtarı olduğu anlaşılsın
        private const int KullaniciBasinaEnFazla = 5;   // aktif anahtar sınırı

        private readonly ApplicationDbContext _context;

        public McpAnahtarService(ApplicationDbContext context)
        {
            _context = context;
        }

        public Task<List<McpAnahtari>> GetForUserAsync(string userId)
        {
            return _context.McpAnahtarlari
                .AsNoTracking()
                .Where(k => k.UserId == userId)
                .OrderByDescending(k => k.OlusturulmaTarihi)
                .ToListAsync();
        }

        public async Task<IslemSonucu<string>> CreateAsync(string userId, string ad)
        {
            ad = (ad ?? string.Empty).Trim();
            if (ad.Length == 0 || ad.Length > 50)
                return IslemSonucu<string>.Hata("Anahtar adı 1-50 karakter olmalıdır.");

            var aktifSayisi = await _context.McpAnahtarlari.CountAsync(k => k.UserId == userId && k.IptalTarihi == null);
            if (aktifSayisi >= KullaniciBasinaEnFazla)
                return IslemSonucu<string>.Hata($"En fazla {KullaniciBasinaEnFazla} aktif anahtarınız olabilir. Önce kullanmadığınız bir anahtarı iptal edin.");

            // Kriptografik olarak güvenli 24 rastgele byte -> 48 karakter hex  (ör. vk_3f9a2c...)
            var anahtar = AnahtarOnEki + Convert.ToHexString(RandomNumberGenerator.GetBytes(24)).ToLowerInvariant();

            _context.McpAnahtarlari.Add(new McpAnahtari
            {
                UserId = userId,
                Ad = ad,
                AnahtarHash = Hashle(anahtar),          // veritabanına SADECE hash yazılır
                OnEk = anahtar[..10],
                OlusturulmaTarihi = DateTime.Now
            });
            await _context.SaveChangesAsync();

            return IslemSonucu<string>.Basari(anahtar, $"'{ad}' anahtarı oluşturuldu.");
        }

        public async Task<IslemSonucu> RevokeAsync(int id, string userId)
        {
            // Sadece kendi anahtarını iptal edebilir
            var kayit = await _context.McpAnahtarlari.FirstOrDefaultAsync(k => k.Id == id && k.UserId == userId);
            if (kayit == null)
                return IslemSonucu.Hata("Anahtar bulunamadı.");

            if (kayit.IptalTarihi != null)
                return IslemSonucu.Hata("Bu anahtar zaten iptal edilmiş.");

            kayit.IptalTarihi = DateTime.Now;
            await _context.SaveChangesAsync();
            return IslemSonucu.Basari($"'{kayit.Ad}' anahtarı iptal edildi. Bu anahtarla bağlanan istemciler artık erişemez.");
        }

        public async Task<ApplicationUser?> ValidateAsync(string anahtar)
        {
            if (string.IsNullOrWhiteSpace(anahtar) || !anahtar.StartsWith(AnahtarOnEki))
                return null;

            // Gelen anahtarın hash'i hesaplanır ve veritabanındaki hash ile karşılaştırılır
            var hash = Hashle(anahtar.Trim());
            var kayit = await _context.McpAnahtarlari
                .Include(k => k.User)
                .FirstOrDefaultAsync(k => k.AnahtarHash == hash && k.IptalTarihi == null);

            if (kayit == null)
                return null;

            // Son kullanım zamanını güncelle (her istekte değil, en fazla dakikada bir)
            if (kayit.SonKullanim == null || kayit.SonKullanim < DateTime.Now.AddMinutes(-1))
            {
                kayit.SonKullanim = DateTime.Now;
                await _context.SaveChangesAsync();
            }

            return kayit.User;
        }

        // SHA-256 özeti. Anahtar yüksek entropili rastgele bir değer olduğu için (şifrelerin aksine)
        // tuz (salt) veya yavaş hash algoritmasına gerek yoktur.
        private static string Hashle(string anahtar) =>
            Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(anahtar)));
    }
}
