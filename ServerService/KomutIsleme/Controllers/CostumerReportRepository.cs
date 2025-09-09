using KomutIsleme.Controllers;
using Microsoft.EntityFrameworkCore;
using ortakLibrary;
using static KomutIsleme.Controllers.DTO; // DTO'ları kullanabilmek için

public class CustomerReportRepository
{
    private readonly LogoDbContext _context;

    public CustomerReportRepository(LogoDbContext context)
    {
        _context = context;
    }

    // DEĞİŞİKLİK: IQueryable yerine doğrudan List<T> döndürüyor.
    public async Task<List<CustomerReportAssignmentDto>> GetAllAssignmentsAsync()
    {
        return await _context.LogoInfos
            .SelectMany(c => c.Reports, (customer, report) => new CustomerReportAssignmentDto
            {
                cus_ID = customer.cus_ID,
                query_ID = report.query_ID
            })
            .ToListAsync(); // Veritabanından tüm listeyi çekip döndürür.
    }

    // DEĞİŞİKLİK: IQueryable yerine doğrudan List<T> döndürüyor.
    public async Task<List<LookupDto>> GetCustomersLookupAsync()
    {
        return await _context.LogoInfos
            .Select(c => new LookupDto { Value = c.cus_ID, Text = c.CusName })
            .ToListAsync(); // Veritabanından tüm listeyi çekip döndürür.
    }

    // DEĞİŞİKLİK: IQueryable yerine doğrudan List<T> döndürüyor.
    public async Task<List<LookupDto>> GetReportsLookupAsync()
    {
        return await _context.QueryTables
            .Select(r => new LookupDto { Value = r.query_ID, Text = r.RaporName })
            .ToListAsync(); // Veritabanından tüm listeyi çekip döndürür.
    }

    // GetCustomerWithReportsAsync metodu zaten tek bir nesne döndürdüğü için değişikliğe gerek yok.
    public async Task<LogoInfo> GetCustomerWithReportsAsync(int customerId)
    {
        return await _context.LogoInfos
            .Include(c => c.Reports)
            .FirstAsync(c => c.cus_ID == customerId);
    }
    // POST ve DELETE metotları aynı kalabilir.
    public async Task AssignReportToCustomerAsync(int customerId, int reportId)
    {
        var customer = await _context.LogoInfos.Include(c => c.Reports).FirstOrDefaultAsync(c => c.cus_ID == customerId);
        if (customer == null) throw new KeyNotFoundException("Müşteri bulunamadı.");

        var report = await _context.QueryTables.FindAsync(reportId);
        if (report == null) throw new KeyNotFoundException("Rapor bulunamadı.");

        if (customer.Reports.Any(r => r.query_ID == reportId))
            throw new InvalidOperationException("Bu rapor bu müşteriye zaten atanmış.");

        customer.Reports.Add(report);
        await _context.SaveChangesAsync();
    }

    public async Task<bool> RemoveReportFromCustomerAsync(int customerId, int reportId)
    {
        var customer = await _context.LogoInfos.Include(c => c.Reports).FirstOrDefaultAsync(c => c.cus_ID == customerId);
        if (customer == null) return false;

        var reportToRemove = customer.Reports.FirstOrDefault(r => r.query_ID == reportId);
        if (reportToRemove == null) return false;

        customer.Reports.Remove(reportToRemove);
        await _context.SaveChangesAsync();
        return true;
    }
    public async Task UpdateAssingmentAsync(int customerId , int oldReportId, int newReportId)
    {
        var customer = await _context.LogoInfos.Include(c => c.Reports)
            .FirstOrDefaultAsync(c => c.cus_ID == customerId);
        if (customer == null)
            throw new KeyNotFoundException("müşteri bulunamadı.");

        var oldReport = customer.Reports.FirstOrDefault(r => r.query_ID == oldReportId);
        if (oldReport == null)
            throw new KeyNotFoundException("güncellenecek eski rapor bulunamadı.");

        var newReport = await _context.QueryTables.FindAsync(newReportId);
        if (newReport == null)
            throw new KeyNotFoundException("yeni rapor bulunamadı.");

        if (customer.Reports.Any(r => r.query_ID == newReportId))
            throw new InvalidOperationException("Bu rapor zaten müşteriye atanmış.");

        customer.Reports.Remove(oldReport);
        customer.Reports.Add(newReport);

        await _context.SaveChangesAsync();
    }
}