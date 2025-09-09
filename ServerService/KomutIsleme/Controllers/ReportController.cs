using Microsoft.AspNetCore.Mvc;
using ortakLibrary;
using KomutIsleme.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ReportsController : ControllerBase
{
    private readonly ReportRepository _repository;

    public ReportsController(ReportRepository repository)
    {
        _repository = repository;
    }

    // GET: api/reports
    [HttpGet]
    public async Task<ActionResult<IEnumerable<DTO.ReportDto>>> GetReports()
    {
        var reports = await _repository.GetAllReportsAsync();

        var dtoList = reports.Select(r => new DTO.ReportDto
        {
            query_ID = r.query_ID,
            RaporName = r.RaporName,
            ReportSql = r.ReportSql
        }).ToList();

        return Ok(dtoList);
    }

    // GET: api/reports/5
    [HttpGet("{id}")]
    public async Task<ActionResult<DTO.ReportDto>> GetReport(int id)
    {
        var report = await _repository.GetReportByIdAsync(id);

        if (report == null)
            return NotFound("Rapor bulunamadı.");

        var dto = new DTO.ReportDto
        {
            query_ID = report.query_ID,
            RaporName = report.RaporName,
            ReportSql = report.ReportSql
        };

        return Ok(dto);
    }

    // POST: api/reports
    [HttpPost]
    public async Task<ActionResult<DTO.ReportDto>> PostReport([FromBody] DTO.ReportCreateDto reportDto)
    {
        if (reportDto == null)
            return BadRequest("Rapor verisi boş olamaz.");

        var report = new query_table
        {
            RaporName = reportDto.RaporName
        };

        try
        {
            var createdReport = await _repository.AddReportAsync(report);

            var dto = new DTO.ReportDto
            {
                query_ID = createdReport.query_ID,
                RaporName = createdReport.RaporName,
                ReportSql =createdReport.ReportSql
            };

            return CreatedAtAction(nameof(GetReport), new { id = dto.query_ID }, dto);
        }
        catch (ArgumentException ex)
        {
            // "Rapor adı boş olamaz." hatasını yakalar.
            return BadRequest(ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            // "Bu rapor adı zaten kayıtlı." hatasını yakalar.
            return Conflict(ex.Message);
        }
    }

    // PUT: api/reports/5
    [HttpPut("{id}")]
    public async Task<IActionResult> PutReport(int id, [FromBody] DTO.ReportUpdateDto reportDto)
    {
        var report = await _repository.GetReportByIdAsync(id);

        if (report == null)
            return NotFound("Rapor bulunamadı.");

        report.RaporName = reportDto.RaporName;
        // Customers kısmı artık yok

        await _repository.UpdateReportAsync(report);

        return NoContent();
    }

    // DELETE: api/reports/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteReport(int id)
    {
        try
        {
            await _repository.DeleteReportAsync(id);
            return NoContent();
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(ex.Message);
        }
    }
}

