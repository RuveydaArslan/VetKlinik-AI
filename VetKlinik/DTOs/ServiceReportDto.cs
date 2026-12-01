namespace VetKlinik.DTOs
{
    // GET /api/reports/services : hizmet türüne göre randevu sayısı ve ciro
    public class ServiceReportDto
    {
        public int ServiceId { get; set; }
        public string ServiceName { get; set; } = string.Empty;
        public int ToplamRandevu { get; set; }
        public int Tamamlanan { get; set; }
        public int Bekleyen { get; set; }
        public int Onaylanan { get; set; }
        public int IptalVeRed { get; set; }
        public decimal Ciro { get; set; }            // tamamlanan randevuların toplam ücreti
        public decimal BeklenenGelir { get; set; }   // bekleyen + onaylanan randevuların toplam ücreti
    }

    public class ServiceReportSummaryDto
    {
        public DateOnly? Baslangic { get; set; }
        public DateOnly? Bitis { get; set; }
        public int ToplamRandevu { get; set; }
        public decimal ToplamCiro { get; set; }
        public List<ServiceReportDto> Hizmetler { get; set; } = new();
    }

    // Hata cevaplarında ortak biçim: { "mesaj": "..." }
    public record HataDto(string Mesaj);
}
