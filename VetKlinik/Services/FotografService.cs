using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;

namespace VetKlinik.Services
{
    public class FotografService : IFotografService
    {
        private static readonly string[] IzinliUzantilar = { ".jpg", ".jpeg", ".png", ".webp" };
        private const long MaksimumBoyut = 2 * 1024 * 1024; // 2 MB

        private readonly IWebHostEnvironment _ortam; // wwwroot klasörünün diskteki yerini verir

        public FotografService(IWebHostEnvironment ortam)
        {
            _ortam = ortam;
        }

        public async Task<IslemSonucu<string>> KaydetAsync(IFormFile dosya, string klasor)
        {
            // 1) Boş dosya
            if (dosya == null || dosya.Length == 0)
                return IslemSonucu<string>.Hata("Seçilen dosya boş.");

            // 2) Boyut kontrolü
            if (dosya.Length > MaksimumBoyut)
                return IslemSonucu<string>.Hata("Fotoğraf en fazla 2 MB olabilir.");

            // 3) Uzantı kontrolü
            var uzanti = Path.GetExtension(dosya.FileName).ToLowerInvariant();
            if (!IzinliUzantilar.Contains(uzanti))
                return IslemSonucu<string>.Hata("Sadece JPG, PNG veya WEBP formatında fotoğraf yüklenebilir.");

            // 4) İçerik kontrolü: uzantısı .jpg yapılmış başka bir dosya (ör. .exe) yüklenmesin diye
            //    dosyanın ilk byte'larındaki "imza" gerçekten resim formatına mı ait, bakılır
            if (!await ImzaGecerliMiAsync(dosya, uzanti))
                return IslemSonucu<string>.Hata("Dosyanın içeriği geçerli bir resim değil.");

            // 5) Kaydet: kullanıcının verdiği dosya adı KULLANILMAZ, rastgele benzersiz bir ad üretilir
            //    (aynı isimli dosyaların üst üste yazılmasını ve zararlı dosya adlarını önler)
            var klasorYolu = Path.Combine(_ortam.WebRootPath, "uploads", klasor);
            Directory.CreateDirectory(klasorYolu);

            var dosyaAdi = $"{Guid.NewGuid():N}{uzanti}";
            var tamYol = Path.Combine(klasorYolu, dosyaAdi);

            await using (var akis = new FileStream(tamYol, FileMode.CreateNew))
            {
                await dosya.CopyToAsync(akis);
            }

            return IslemSonucu<string>.Basari($"/uploads/{klasor}/{dosyaAdi}", "Fotoğraf yüklendi.");
        }

        public void Sil(string? webYolu)
        {
            if (string.IsNullOrWhiteSpace(webYolu) || !webYolu.StartsWith("/uploads/"))
                return;

            var uploadsKlasoru = Path.GetFullPath(Path.Combine(_ortam.WebRootPath, "uploads"));
            var tamYol = Path.GetFullPath(Path.Combine(_ortam.WebRootPath, webYolu.TrimStart('/')));

            // Güvenlik: "../" gibi ifadelerle uploads klasörünün dışındaki bir dosya silinemesin
            if (!tamYol.StartsWith(uploadsKlasoru))
                return;

            if (File.Exists(tamYol))
                File.Delete(tamYol);
        }

        // Dosya imzası (magic number) kontrolü
        private static async Task<bool> ImzaGecerliMiAsync(IFormFile dosya, string uzanti)
        {
            var b = new byte[12];
            int okunan;
            await using (var akis = dosya.OpenReadStream())
            {
                okunan = await akis.ReadAsync(b.AsMemory(0, b.Length));
            }
            if (okunan < 4)
                return false;

            return uzanti switch
            {
                ".jpg" or ".jpeg" => b[0] == 0xFF && b[1] == 0xD8 && b[2] == 0xFF,                    // JPEG
                ".png" => b[0] == 0x89 && b[1] == 0x50 && b[2] == 0x4E && b[3] == 0x47,              // ‰PNG
                ".webp" => okunan >= 12 && b[0] == 'R' && b[1] == 'I' && b[2] == 'F' && b[3] == 'F'  // RIFF....WEBP
                                        && b[8] == 'W' && b[9] == 'E' && b[10] == 'B' && b[11] == 'P',
                _ => false
            };
        }
    }
}
