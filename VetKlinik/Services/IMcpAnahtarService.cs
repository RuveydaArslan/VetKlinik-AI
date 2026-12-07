using VetKlinik.Models;

namespace VetKlinik.Services
{
    // MCP erişim anahtarlarının oluşturulması, iptali ve doğrulanması
    public interface IMcpAnahtarService
    {
        Task<List<McpAnahtari>> GetForUserAsync(string userId);

        // Başarılıysa Veri = anahtarın düz hali (kullanıcıya YALNIZCA BİR KEZ gösterilir, saklanmaz)
        Task<IslemSonucu<string>> CreateAsync(string userId, string ad);

        Task<IslemSonucu> RevokeAsync(int id, string userId);

        // Gelen anahtar geçerli ve aktifse sahibini döndürür, değilse null
        Task<ApplicationUser?> ValidateAsync(string anahtar);
    }
}
