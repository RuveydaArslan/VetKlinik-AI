namespace VetKlinik.DTOs
{
    // API cevaplarında Entity yerine DTO (Data Transfer Object) döndürüyoruz:
    //  - Sadece gerekli alanlar dışarı açılır (ör. kullanıcı hesabı Id'si, şifre hash'i vb. asla gitmez)
    //  - İlişkili nesneler arasındaki döngüsel referans (Hekim -> Klinik -> Hekimler ...) JSON hatası çıkarmaz
    //  - Veritabanı modeli değişse bile API sözleşmesi sabit kalır

    public class VetDto
    {
        public int Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string? Title { get; set; }
        public string ClinicName { get; set; } = string.Empty;
        public bool IsActive { get; set; }
        public List<string> Specialties { get; set; } = new();
        public List<string> Services { get; set; } = new();
    }

    // GET /api/vets/available cevabı: hekim ve o günkü boş başlangıç saatleri
    public class AvailableVetDto
    {
        public int VeterinarianId { get; set; }
        public string HekimAdi { get; set; } = string.Empty;
        public List<string> Saatler { get; set; } = new();   // "09:00", "09:30" ...
    }

    // GET /api/vets/available-days cevabı: takvimdeki bir gün
    public class AvailableDayDto
    {
        public DateOnly Tarih { get; set; }
        public int BosSaat { get; set; }
        public bool Secilebilir { get; set; }
    }
}
