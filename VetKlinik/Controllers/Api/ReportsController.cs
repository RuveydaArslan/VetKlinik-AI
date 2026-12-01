using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VetKlinik.Data;
using VetKlinik.DTOs;
using VetKlinik.Services;

namespace VetKlinik.Controllers.Api
{
    // REST API: raporlar (sadece Admin)
    [ApiController]
    [Route("api/reports")]
    [Produces("application/json")]
    [Authorize(Roles = Roles.Admin)]   // giriş yoksa 401, Admin değilse 403
    public class ReportsController : ControllerBase
    {
        private readonly IReportService _raporService;

        public ReportsController(IReportService raporService)
        {
            _raporService = raporService;
        }

        /// <summary>Hizmet türüne göre randevu sayısı ve ciro raporu. İsteğe bağlı tarih aralığı.</summary>
        // GET /api/reports/services?baslangic=2026-11-01&bitis=2026-12-31
        [HttpGet("services")]
        [ProducesResponseType(typeof(ServiceReportSummaryDto), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(HataDto), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<ActionResult<ServiceReportSummaryDto>> GetServiceReport(DateOnly? baslangic, DateOnly? bitis)
        {
            if (baslangic.HasValue && bitis.HasValue && bitis < baslangic)
                return BadRequest(new HataDto("Bitiş tarihi başlangıç tarihinden önce olamaz."));

            return Ok(await _raporService.GetServiceReportAsync(baslangic, bitis));
        }
    }
}
