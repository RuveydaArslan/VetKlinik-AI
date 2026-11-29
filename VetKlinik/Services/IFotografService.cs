using Microsoft.AspNetCore.Http;

namespace VetKlinik.Services
{
    // Yüklenen fotoğrafların güvenli şekilde kaydedilmesi ve silinmesi
    public interface IFotografService
    {
        // Dosyayı kontrol edip wwwroot/uploads/{klasor}/ altına kaydeder; başarılıysa web yolunu döndürür (ör. /uploads/pets/abc.jpg)
        Task<IslemSonucu<string>> KaydetAsync(IFormFile dosya, string klasor);

        // Web yolu verilen fotoğrafı diskten siler (yoksa bir şey yapmaz)
        void Sil(string? webYolu);
    }
}
