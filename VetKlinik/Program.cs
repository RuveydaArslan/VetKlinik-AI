using System.Globalization;
using System.Text.Encodings.Web;
using System.Text.Json.Serialization;
using System.Text.Unicode;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Localization;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication;
using VetKlinik.Data;
using VetKlinik.Mcp;
using VetKlinik.Models;
using VetKlinik.Services;

var builder = WebApplication.CreateBuilder(args);

// Veritabanı bağlantı dizesini appsettings.json'dan oku
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("'DefaultConnection' bağlantı dizesi bulunamadı.");

// EF Core: ApplicationDbContext SQL Server kullanacak
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));

// Identity: kullanıcı tipi ApplicationUser, roller IdentityRole
builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
{
    // Admin şifresi "sau" (3 karakter) olduğu için şifre kurallarını gevşetiyoruz
    options.Password.RequiredLength = 3;
    options.Password.RequireDigit = false;
    options.Password.RequireLowercase = false;
    options.Password.RequireUppercase = false;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequiredUniqueChars = 1;

    // E-posta onayı olmadan giriş yapılabilsin
    options.SignIn.RequireConfirmedAccount = false;

    // Aynı e-posta ile iki hesap açılamasın
    options.User.RequireUniqueEmail = true;

    // Kaba kuvvet (brute-force) saldırısına karşı: 5 hatalı şifre denemesinde hesap 5 dakika kilitlensin
    options.Lockout.MaxFailedAccessAttempts = 5;
    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
    options.Lockout.AllowedForNewUsers = true;
})
.AddEntityFrameworkStores<ApplicationDbContext>()       // kullanıcı/rol verisini bu DbContext'te sakla
.AddDefaultTokenProviders()                             // şifre sıfırlama vb. için token üreticileri
.AddErrorDescriber<TurkceIdentityHataMesajlari>();      // Identity hata mesajlarını Türkçe göster

// Giriş çerezi ayarları: giriş yapmamış kullanıcı yetkili bir sayfaya girerse
// kendi yazdığımız AccountController sayfalarına yönlendirilir
builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/Login";
    options.LogoutPath = "/Account/Logout";
    options.AccessDeniedPath = "/Account/AccessDenied";

    // API isteklerinde giriş sayfasına YÖNLENDİRME yapma; doğru HTTP durum kodunu döndür:
    // giriş yapılmamış -> 401 Unauthorized, yetkisi yok -> 403 Forbidden
    options.Events.OnRedirectToLogin = ctx =>
    {
        if (ctx.Request.Path.StartsWithSegments("/api"))
            ctx.Response.StatusCode = StatusCodes.Status401Unauthorized;
        else
            ctx.Response.Redirect(ctx.RedirectUri);
        return Task.CompletedTask;
    };
    options.Events.OnRedirectToAccessDenied = ctx =>
    {
        if (ctx.Request.Path.StartsWithSegments("/api"))
            ctx.Response.StatusCode = StatusCodes.Status403Forbidden;
        else
            ctx.Response.Redirect(ctx.RedirectUri);
        return Task.CompletedTask;
    };
});

// Servis katmanı: iş kuralları tek yerde yazılır.
// MVC controller'ları, REST API ve MCP araçları bu servisleri kullanır.
// AddScoped: her HTTP isteği için bir örnek oluşturulur (DbContext ile aynı ömür).
builder.Services.AddScoped<IClinicService, ClinicService>();
builder.Services.AddScoped<IServiceCatalogService, ServiceCatalogService>();
builder.Services.AddScoped<ISpecialtyService, SpecialtyService>();
builder.Services.AddScoped<IVetService, VetService>();
builder.Services.AddScoped<IPetService, PetService>();
builder.Services.AddScoped<IAppointmentService, AppointmentService>();
builder.Services.AddScoped<IFotografService, FotografService>();
builder.Services.AddScoped<IVaccinationService, VaccinationService>();
builder.Services.AddScoped<IReportService, ReportService>();
builder.Services.AddScoped<IMcpAnahtarService, McpAnahtarService>();

// MCP ucu için ek kimlik doğrulama şeması: "Authorization: Bearer vk_..." (Mcp/McpAnahtarKimlikDogrulama.cs)
// Sitenin geri kalanı Identity çerezini kullanmaya devam eder.
builder.Services.AddAuthentication()
    .AddScheme<AuthenticationSchemeOptions, McpAnahtarKimlikDogrulama>(McpAnahtarKimlikDogrulama.SemaAdi, null);

// MCP politikası: SADECE MCP anahtarı şemasıyla doğrulanmış ve Üye rolündeki kullanıcılar
builder.Services.AddAuthorization(o =>
{
    o.AddPolicy("McpPolitikasi", p => p
        .AddAuthenticationSchemes(McpAnahtarKimlikDogrulama.SemaAdi)
        .RequireAuthenticatedUser()
        .RequireRole(Roles.Uye));
});

builder.Services.AddControllersWithViews(options =>
{
    // Model bağlama (form verisini C# nesnesine çevirme) hata mesajlarını Türkçeleştir
    var m = options.ModelBindingMessageProvider;
    m.SetValueMustNotBeNullAccessor(_ => "Bu alan zorunludur.");
    m.SetMissingBindRequiredValueAccessor(alan => $"{alan} alanı zorunludur.");
    m.SetMissingKeyOrValueAccessor(() => "Bir değer girilmesi zorunludur.");
    m.SetMissingRequestBodyRequiredValueAccessor(() => "İstek gövdesi boş olamaz.");
    m.SetAttemptedValueIsInvalidAccessor((deger, alan) => $"'{deger}' değeri {alan} için geçerli değil.");
    m.SetNonPropertyAttemptedValueIsInvalidAccessor(deger => $"'{deger}' geçerli bir değer değil.");
    m.SetUnknownValueIsInvalidAccessor(alan => $"{alan} için girilen değer geçersiz.");
    m.SetNonPropertyUnknownValueIsInvalidAccessor(() => "Girilen değer geçersiz.");
    m.SetValueIsInvalidAccessor(deger => $"'{deger}' geçerli bir değer değil.");
    m.SetValueMustBeANumberAccessor(alan => $"{alan} alanı bir sayı olmalıdır.");
    m.SetNonPropertyValueMustBeANumberAccessor(() => "Bu alan bir sayı olmalıdır.");
})
.AddJsonOptions(o =>
{
    // API JSON cevapları: Türkçe karakterler kaçış koduna (\u00FC) çevrilmesin, enum'lar metin olarak yazılsın
    o.JsonSerializerOptions.Encoder = JavaScriptEncoder.Create(UnicodeRanges.All);
    o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
})
.ConfigureApiBehaviorOptions(o =>
{
    // [ApiController] otomatik doğrulama hatası (400) başlığını Türkçeleştir
    o.InvalidModelStateResponseFactory = ctx =>
    {
        var detay = new Microsoft.AspNetCore.Mvc.ValidationProblemDetails(ctx.ModelState)
        {
            Title = "Gönderilen veriler geçersiz.",
            Status = StatusCodes.Status400BadRequest
        };
        return new Microsoft.AspNetCore.Mvc.BadRequestObjectResult(detay);
    };
});

// MCP araçlarının isteği yapan kullanıcıyı (HttpContext.User) okuyabilmesi için
builder.Services.AddHttpContextAccessor();

// MCP (Model Context Protocol) sunucusu: yapay zekâ asistanlarının çağırabileceği araçlar (Mcp/VetKlinikAraclari.cs)
builder.Services
    .AddMcpServer(o =>
    {
        o.ServerInfo = new() { Name = "vetklinik", Version = "1.0.0" };
    })
    .WithHttpTransport()          // Streamable HTTP: istemci /mcp adresine HTTP POST ile bağlanır
    .WithToolsFromAssembly();     // [McpServerToolType] sınıflarındaki [McpServerTool] metotlarını bulup kaydeder

// REST API dokümantasyonu (OpenAPI): /openapi/v1.json
builder.Services.AddOpenApi(o =>
{
    o.AddDocumentTransformer((belge, baglam, iptal) =>
    {
        belge.Info.Title = "VetKlinik REST API";
        belge.Info.Description = "Veteriner Kliniği Randevu ve Hasta Takip Sistemi — hekimler, uygun saatler, aşı takvimi, randevular ve hizmet bazlı ciro raporu. " +
                                 "Yetki gerektiren uçlar için önce siteye giriş yapın (aynı tarayıcı çerezi kullanılır).";
        return Task.CompletedTask;
    });
});

var app = builder.Build();

// Uygulama açılırken rolleri ve admin hesabını oluştur (yoksa)
using (var scope = app.Services.CreateScope())
{
    await SeedData.InitializeAsync(scope.ServiceProvider);
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

// Güvenlik başlıkları (her cevaba eklenir)
app.Use(async (context, next) =>
{
    var h = context.Response.Headers;
    h["X-Content-Type-Options"] = "nosniff";                    // tarayıcı dosya türünü tahmin etmesin
    h["X-Frame-Options"] = "DENY";                              // site başka sitelerde iframe içinde açılamasın (clickjacking)
    h["Referrer-Policy"] = "strict-origin-when-cross-origin";   // başka sitelere tam adres sızmasın
    await next();
});

// 404, 403 gibi gövdesiz hata cevapları için Türkçe sayfa (/Home/Durum/404).
// API (/api) ve MCP (/mcp) istekleri HARİÇ: onlar durum kodunu ve JSON'u olduğu gibi döndürmeli.
app.UseWhen(
    ctx => !ctx.Request.Path.StartsWithSegments("/api") && !ctx.Request.Path.StartsWithSegments("/mcp"),
    dal => dal.UseStatusCodePagesWithReExecute("/Home/Durum/{0}"));

// HTTPS yönlendirmesi: /mcp HARİÇ.
// MCP Inspector gibi Node.js tabanlı istemciler geliştirme sertifikasına güvenmediği için
// MCP ucunu yerelde http://localhost:5177/mcp adresinden de kullanabilelim.
app.UseWhen(ctx => !ctx.Request.Path.StartsWithSegments("/mcp"), dal => dal.UseHttpsRedirection());

// Çalışma sırasında yüklenen dosyalar (wwwroot/uploads/...) için.
// MapStaticAssets yalnızca derleme anında var olan dosyaları sunar; sonradan yüklenen fotoğraflar için UseStaticFiles gerekir.
app.UseStaticFiles();

// Uygulamanın kültürü her bilgisayarda Türkçe (tr-TR) olsun:
// ondalık ayırıcı virgül (1.500,50), tarih biçimi gg.aa.yyyy.
// Böylece formdaki "500,50" gibi ücretler doğru okunur.
var trKultur = new CultureInfo("tr-TR");
app.UseRequestLocalization(new RequestLocalizationOptions
{
    DefaultRequestCulture = new RequestCulture(trKultur),
    SupportedCultures = new[] { trKultur },
    SupportedUICultures = new[] { trKultur }
});
app.UseRouting();

app.UseAuthentication(); // kullanıcı kim? (giriş bilgisini okur)
app.UseAuthorization();  // bu sayfaya girebilir mi? (yetki kontrolü)

app.MapStaticAssets();

// Area'lar için rota: /Admin/Dashboard, /Vet/Dashboard ...
// (default rotadan ÖNCE tanımlanmalı)
app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Dashboard}/{action=Index}/{id?}")
    .WithStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

// REST API controller'ları ([Route("api/...")] ile tanımlı)
app.MapControllers();

// MCP ucu: http(s)://localhost:.../mcp
// Yetkilendirme ile korunur: geçerli bir MCP anahtarı olmadan 401, Üye değilse 403 döner.
app.MapMcp("/mcp").RequireAuthorization("McpPolitikasi");

// API dokümantasyonu ve test arayüzü (sadece geliştirme ortamında)
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();   // /openapi/v1.json
    app.UseSwaggerUI(o =>
    {
        o.SwaggerEndpoint("/openapi/v1.json", "VetKlinik API v1");
        o.RoutePrefix = "swagger";    // /swagger adresinden açılır
        o.DocumentTitle = "VetKlinik API";
    });
}

app.Run();
