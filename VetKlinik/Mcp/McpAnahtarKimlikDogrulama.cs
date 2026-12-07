using System.Security.Claims;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using VetKlinik.Models;
using VetKlinik.Services;

namespace VetKlinik.Mcp
{
    // "Authorization: Bearer vk_..." başlığını okuyan kimlik doğrulama işleyicisi (authentication handler).
    // MCP istemcileri (Inspector, Claude Desktop, VS Code) tarayıcı çerezi gönderemediği için
    // /mcp ucunda kullanıcı bu anahtarla tanınır.
    public class McpAnahtarKimlikDogrulama : AuthenticationHandler<AuthenticationSchemeOptions>
    {
        public const string SemaAdi = "McpAnahtari";

        private readonly IMcpAnahtarService _anahtarService;
        private readonly UserManager<ApplicationUser> _userManager;

        public McpAnahtarKimlikDogrulama(IOptionsMonitor<AuthenticationSchemeOptions> options,
                                         ILoggerFactory logger, UrlEncoder encoder,
                                         IMcpAnahtarService anahtarService, UserManager<ApplicationUser> userManager)
            : base(options, logger, encoder)
        {
            _anahtarService = anahtarService;
            _userManager = userManager;
        }

        protected override async Task<AuthenticateResult> HandleAuthenticateAsync()
        {
            // 1) Authorization başlığı var mı ve "Bearer " ile mi başlıyor?
            var baslik = Request.Headers.Authorization.ToString();
            if (string.IsNullOrEmpty(baslik) || !baslik.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
                return AuthenticateResult.NoResult();   // anahtar gönderilmemiş -> yetkilendirme 401 döndürür

            var anahtar = baslik["Bearer ".Length..].Trim();

            // 2) Anahtar geçerli mi? (hash eşleşmesi + iptal edilmemiş)
            var kullanici = await _anahtarService.ValidateAsync(anahtar);
            if (kullanici == null)
                return AuthenticateResult.Fail("Geçersiz veya iptal edilmiş MCP anahtarı.");

            // 3) Kullanıcının kimliğini (Id, ad, roller) oluştur. MCP araçları userId'yi buradan okur.
            var bilgiler = new List<Claim>
            {
                new(ClaimTypes.NameIdentifier, kullanici.Id),
                new(ClaimTypes.Name, kullanici.UserName ?? kullanici.Email ?? kullanici.Id)
            };
            foreach (var rol in await _userManager.GetRolesAsync(kullanici))
                bilgiler.Add(new Claim(ClaimTypes.Role, rol));

            var kimlik = new ClaimsIdentity(bilgiler, SemaAdi);
            return AuthenticateResult.Success(new AuthenticationTicket(new ClaimsPrincipal(kimlik), SemaAdi));
        }

        // Anahtar yoksa / geçersizse: 401 + hangi yöntemle kimlik doğrulanacağını belirten başlık
        protected override Task HandleChallengeAsync(AuthenticationProperties properties)
        {
            Response.StatusCode = StatusCodes.Status401Unauthorized;
            Response.Headers.WWWAuthenticate = "Bearer realm=\"VetKlinik MCP\"";
            return Task.CompletedTask;
        }
    }
}
