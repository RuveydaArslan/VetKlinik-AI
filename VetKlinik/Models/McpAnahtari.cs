using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace VetKlinik.Models
{
    // Üyenin yapay zekâ asistanını (MCP istemcisini) uygulamaya bağlamak için oluşturduğu kişisel erişim anahtarı.
    // GÜVENLİK: Anahtarın KENDİSİ veritabanında saklanmaz, sadece SHA-256 özeti (hash) saklanır.
    // Veritabanı ele geçirilse bile hash'ten anahtar geri elde edilemez. Anahtar kullanıcıya yalnızca bir kez gösterilir.
    public class McpAnahtari
    {
        public int Id { get; set; }

        [Required]
        public string UserId { get; set; } = string.Empty;
        public ApplicationUser? User { get; set; }

        [Required(ErrorMessage = "Anahtar adı zorunludur.")]
        [StringLength(50, ErrorMessage = "Anahtar adı en fazla 50 karakter olabilir.")]
        [Display(Name = "Anahtar Adı")]
        public string Ad { get; set; } = string.Empty;   // ör. "Claude Desktop", "MCP Inspector"

        // Anahtarın SHA-256 özeti (64 karakter hex)
        [Required]
        [StringLength(64)]
        public string AnahtarHash { get; set; } = string.Empty;

        // Listede hangi anahtar olduğunu tanımak için ilk birkaç karakter (ör. "vk_3f9a2c")
        [StringLength(12)]
        [Display(Name = "Anahtar")]
        public string OnEk { get; set; } = string.Empty;

        [Display(Name = "Oluşturulma")]
        public DateTime OlusturulmaTarihi { get; set; } = DateTime.Now;

        [Display(Name = "Son Kullanım")]
        public DateTime? SonKullanim { get; set; }

        [Display(Name = "İptal Tarihi")]
        public DateTime? IptalTarihi { get; set; }

        [NotMapped]
        public bool Aktif => IptalTarihi == null;
    }
}
