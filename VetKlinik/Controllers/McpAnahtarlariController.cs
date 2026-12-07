using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;
using Microsoft.AspNetCore.Mvc;
using VetKlinik.Data;
using VetKlinik.Services;

namespace VetKlinik.Controllers
{
    // Üye: yapay zekâ asistanını bağlamak için kişisel MCP anahtarlarını yönetir
    [Authorize(Roles = Roles.Uye)]
    public class McpAnahtarlariController : Controller
    {
        private readonly IMcpAnahtarService _anahtarService;
        private readonly IServer _sunucu;

        public McpAnahtarlariController(IMcpAnahtarService anahtarService, IServer sunucu)
        {
            _anahtarService = anahtarService;
            _sunucu = sunucu;
        }

        private string UserId => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

        // GET: /McpAnahtarlari
        public async Task<IActionResult> Index()
        {
            ViewBag.McpUrl = McpAdresi();
            return View(await _anahtarService.GetForUserAsync(UserId));
        }

        // POST: /McpAnahtarlari/Olustur
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Olustur(string ad)
        {
            var sonuc = await _anahtarService.CreateAsync(UserId, ad);
            if (!sonuc.Basarili)
            {
                TempData["Hata"] = sonuc.Mesaj;
                return RedirectToAction(nameof(Index));
            }

            // Anahtar YÖNLENDİRME YAPILMADAN doğrudan bu cevapta gösterilir (bir daha gösterilemez, hiçbir yerde saklanmaz)
            ViewBag.Anahtar = sonuc.Veri;
            ViewBag.Ad = ad.Trim();
            ViewBag.McpUrl = McpAdresi();
            return View("Olusturuldu");
        }

        // POST: /McpAnahtarlari/IptalEt/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> IptalEt(int id)
        {
            var sonuc = await _anahtarService.RevokeAsync(id, UserId);
            TempData[sonuc.Basarili ? "Basari" : "Hata"] = sonuc.Mesaj;
            return RedirectToAction(nameof(Index));
        }

        // MCP istemcilerinin bağlanacağı adres.
        // Yerelde Node.js tabanlı istemciler geliştirme sertifikasına güvenmediği için http adresi tercih edilir.
        private string McpAdresi()
        {
            var adresler = _sunucu.Features.Get<IServerAddressesFeature>()?.Addresses;
            var httpAdres = adresler?.FirstOrDefault(a => a.StartsWith("http://"));
            var kok = httpAdres ?? $"{Request.Scheme}://{Request.Host}";
            return kok.TrimEnd('/') + "/mcp";
        }
    }
}
