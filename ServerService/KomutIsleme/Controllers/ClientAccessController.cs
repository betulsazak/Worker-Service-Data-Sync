
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ortakLibrary;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using static KomutIsleme.Controllers.DTO;

namespace KomutIsleme.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ClientAccessController : ControllerBase
    {
        private readonly LogoDbContext _context;
        private const string ExpectedApiKey = "Dogalkaynaksuyu-9010";

        public ClientAccessController(LogoDbContext context)
        {
            _context = context;
        }


        // --- API Endpoint ---

        [HttpPost("getreports")]
        public async Task<IActionResult> GetReportsByTckn([FromBody] TcknRequestDto request)
        {
            if (!Request.Headers.TryGetValue("X-API-Key", out var receivedApiKey) || receivedApiKey != ExpectedApiKey)
                return Unauthorized("Geçersiz API Anahtarı.");

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            // query_table tablosunu yükle
            var customer = await _context.LogoInfos
                .Include(c => c.Reports) 
                .FirstOrDefaultAsync(c => c.TCVKN == request.TCVKN);

            if (customer == null)
                return NotFound("Bu TCVKN ile eşleşen bir müşteri bulunamadı.");

            // DTO'ya map et
            var response = new ReportsResponseDto
            {
                CustomerName = customer.CusName,
                Reports = customer.Reports.Select(r => new ReportDto
                {
                    query_ID = r.query_ID,
                    RaporName = r.RaporName,
                    ReportSql = r.ReportSql
                }).ToList()
            };

            return Ok(response);
        }



    }
}
