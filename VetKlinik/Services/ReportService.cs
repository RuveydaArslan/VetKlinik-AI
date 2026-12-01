using Microsoft.EntityFrameworkCore;
using VetKlinik.Data;
using VetKlinik.DTOs;
using VetKlinik.Models;

namespace VetKlinik.Services
{
    public class ReportService : IReportService
    {
        private readonly ApplicationDbContext _context;

        public ReportService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<ServiceReportSummaryDto> GetServiceReportAsync(DateOnly? baslangic, DateOnly? bitis)
        {
            var sorgu = _context.Appointments.AsNoTracking().AsQueryable();

            // LINQ ile filtreleme: tarih aralığı
            if (baslangic.HasValue)
            {
                var bas = baslangic.Value.ToDateTime(TimeOnly.MinValue);
                sorgu = sorgu.Where(a => a.StartTime >= bas);
            }
            if (bitis.HasValue)
            {
                var bit = bitis.Value.AddDays(1).ToDateTime(TimeOnly.MinValue);
                sorgu = sorgu.Where(a => a.StartTime < bit);
            }

            // LINQ GroupBy + Count + Sum: hizmet türüne göre randevu sayıları ve ciro.
            // Bu sorgu EF Core tarafından TEK bir SQL "GROUP BY" sorgusuna çevrilir;
            // hesaplama veritabanında yapılır, tüm randevular belleğe çekilmez.
            var satirlar = await sorgu
                .GroupBy(a => a.ServiceId)
                .Select(g => new ServiceReportDto
                {
                    ServiceId = g.Key,
                    ToplamRandevu = g.Count(),
                    Tamamlanan = g.Count(a => a.Status == AppointmentStatus.Tamamlandi),
                    Bekleyen = g.Count(a => a.Status == AppointmentStatus.Bekliyor),
                    Onaylanan = g.Count(a => a.Status == AppointmentStatus.Onaylandi),
                    IptalVeRed = g.Count(a => a.Status == AppointmentStatus.IptalEdildi || a.Status == AppointmentStatus.Reddedildi),
                    Ciro = g.Where(a => a.Status == AppointmentStatus.Tamamlandi).Sum(a => a.Price),
                    BeklenenGelir = g.Where(a => a.Status == AppointmentStatus.Bekliyor || a.Status == AppointmentStatus.Onaylandi).Sum(a => a.Price)
                })
                .OrderByDescending(r => r.Ciro)
                .ThenByDescending(r => r.ToplamRandevu)
                .ToListAsync();

            // Hizmet adlarını ekle (tek sorgu)
            var idler = satirlar.Select(s => s.ServiceId).ToList();
            var adlar = await _context.Services
                .Where(s => idler.Contains(s.Id))
                .ToDictionaryAsync(s => s.Id, s => s.Name);
            foreach (var satir in satirlar)
                satir.ServiceName = adlar.GetValueOrDefault(satir.ServiceId, "?");

            return new ServiceReportSummaryDto
            {
                Baslangic = baslangic,
                Bitis = bitis,
                ToplamRandevu = satirlar.Sum(s => s.ToplamRandevu),
                ToplamCiro = satirlar.Sum(s => s.Ciro),
                Hizmetler = satirlar
            };
        }
    }
}
