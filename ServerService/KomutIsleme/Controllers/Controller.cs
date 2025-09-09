using Microsoft.AspNetCore.Mvc;
using static KomutIsleme.Controllers.DTO;

namespace KomutIsleme.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MusteriKontrolController : ControllerBase
    {
        private readonly CustomerReportRepository _repository;

        public MusteriKontrolController(CustomerReportRepository repository)
        {
            _repository = repository;
        }

        
        [HttpGet("assignments")]
        public async Task<IActionResult> GetAssignments()
        {
            var assignments = await _repository.GetAllAssignmentsAsync();
            return Ok(assignments);
        }


        [HttpGet("customers-lookup")]
        public async Task<IActionResult> GetCustomersLookup()
        {
            var lookupData = await _repository.GetCustomersLookupAsync();
            return Ok(lookupData);
        }


        [HttpGet("reports-lookup")]
        public async Task<IActionResult> GetReportsLookup()
        {
            var lookupData = await _repository.GetReportsLookupAsync();
            return Ok(lookupData);
        }



        [HttpPost("customer/{cus_ID}/report/{query_ID}")]
        public async Task<IActionResult> AssignReport(int cus_ID, int query_ID)
        {
            try
            {
                await _repository.AssignReportToCustomerAsync(cus_ID, query_ID);
                return Ok("Rapor müşteriye başarıyla atandı.");
            }
            catch (KeyNotFoundException ex) { return NotFound(ex.Message); }
            catch (InvalidOperationException ex) { return Conflict(ex.Message); }
            catch (Exception ex) { return StatusCode(500, $"Sunucu hatası: {ex.Message}"); }
        }

        [HttpDelete("customer/{cus_ID}/report/{query_ID}")]
        public async Task<IActionResult> RemoveReport(int cus_ID, int query_ID)
        {
            try
            {
                bool isRemoved = await _repository.RemoveReportFromCustomerAsync(cus_ID, query_ID);
                if (!isRemoved)
                    return NotFound($"Belirtilen atama bulunamadı.");
                return Ok("Rapor ataması başarıyla kaldırıldı.");
            }
            catch (Exception ex) { return StatusCode(500, $"Sunucu hatası: {ex.Message}"); }
        }

        [HttpGet("customer/{cus_ID}")]
        public async Task<IActionResult> GetCustomer(int cus_ID)
        {
            try
            {
                // 1. Veritabanından Entity nesnesini (tüm ilişkileriyle) çekiyoruz.
                var customerEntity = await _repository.GetCustomerWithReportsAsync(cus_ID);

                if (customerEntity == null)
                {
                    return NotFound("Müşteri bulunamadı.");
                }

                // 2. Yeni ve boş DTO yaratmak yerine, dolu Entity'den verileri DTO'ya aktarıyoruz.
                var customerDto = new CustomerWithReportsDto
                {
                    cus_ID = customerEntity.cus_ID,
                    CusName = customerEntity.CusName,
                    TCVKN = customerEntity.TCVKN,
                    // İlişkili raporları da ReportDto'ya dönüştürüyoruz.
                    Reports = customerEntity.Reports.Select(r => new ReportDto
                    {
                        query_ID = r.query_ID,
                        RaporName = r.RaporName
                    }).ToList()
                };

                // 3. İçi doldurulmuş DTO'yu istemciye gönderiyoruz.
                return Ok(customerDto);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Sunucu tarafında bir hata oluştu: {ex.Message}");
            }
        }


        [HttpPut("customer/{cus_ID}/report/{oldQuery_ID}/update/{newQuery_ID}")]
        public async Task<IActionResult> UpdateAssingment(int cus_ID,int oldQuery_ID,int newQuery_ID)
        {
            try
            {
                await _repository.UpdateAssingmentAsync(cus_ID, oldQuery_ID, newQuery_ID);
                return Ok("rapor ataması başarıyla güncellendi.");
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(ex.Message);
            }
            catch(InvalidOperationException ex)
            {
                return Conflict(ex.Message);
            }
            catch(Exception ex)
            {
                return StatusCode(500, $"sunucu hatası: {ex.Message}");
            }
        }




    }

}
