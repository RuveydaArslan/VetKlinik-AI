using VetKlinik.DTOs;

namespace VetKlinik.Services
{
    // Raporlama sorguları (LINQ ile gruplama ve toplama)
    public interface IReportService
    {
        // Hizmet türüne göre randevu sayısı ve ciro (isteğe bağlı tarih aralığı)
        Task<ServiceReportSummaryDto> GetServiceReportAsync(DateOnly? baslangic, DateOnly? bitis);
    }
}
