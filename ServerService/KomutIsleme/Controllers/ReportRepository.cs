using Microsoft.EntityFrameworkCore;
using ortakLibrary;

namespace KomutIsleme.Controllers
{
    public class ReportRepository
    {
        private readonly LogoDbContext _context;

        public ReportRepository(LogoDbContext context)
        {
            _context = context;
        }

        // Tüm raporları getir (Bu metodda validasyona gerek yoktur)
        public async Task<List<query_table>> GetAllReportsAsync()
        {
            return await _context.QueryTables.ToListAsync();
        }

        // ID'ye göre rapor getir (Bu metodda validasyona gerek yoktur)
        public async Task<query_table?> GetReportByIdAsync(int reportId)
        {
            return await _context.QueryTables.FirstOrDefaultAsync(r => r.query_ID == reportId);
        }

        // Yeni rapor ekle
        public async Task<query_table> AddReportAsync(query_table report)
        {
            // KONTROL 1: Rapor adı boş veya null olamaz.
            if (string.IsNullOrWhiteSpace(report.RaporName))
                throw new ArgumentException("Rapor adı boş olamaz.", nameof(report.RaporName));

            // KONTROL 2: Bu isimde başka bir rapor var mı? (Duplike kayıt engelleme)
            if (await _context.QueryTables.AnyAsync(r => r.RaporName == report.RaporName))
                throw new InvalidOperationException("Bu rapor adı zaten kayıtlı.");

            _context.QueryTables.Add(report);
            await _context.SaveChangesAsync();
            return report;
        }

        // Rapor güncelle
        public async Task<query_table> UpdateReportAsync(query_table report)
        {
            var existing = await _context.QueryTables.FindAsync(report.query_ID);

            // KONTROL 1: Güncellenmek istenen rapor veritabanında var mı?
            if (existing == null)
                throw new KeyNotFoundException("Güncellenecek rapor bulunamadı.");

            // KONTROL 2: Yeni rapor adı boş veya null olamaz.
            if (string.IsNullOrWhiteSpace(report.RaporName))
                throw new ArgumentException("Rapor adı boş olamaz.", nameof(report.RaporName));

            // KONTROL 3: Eğer rapor adı değiştirilmişse, yeni ad başka bir raporda kullanılıyor mu?
            if (existing.RaporName != report.RaporName &&
                await _context.QueryTables.AnyAsync(r => r.RaporName == report.RaporName))
            {
                throw new InvalidOperationException("Bu rapor adı başka bir rapor tarafından kullanılıyor.");
            }

            // Değişiklikleri uygula
            existing.RaporName = report.RaporName;

            await _context.SaveChangesAsync();
            return existing;
        }

        // Rapor sil
        public async Task DeleteReportAsync(int reportId) 
        {
           
            var report = await _context.QueryTables
                                       .Include(r => r.Customers) // İlişkili müşterileri sorguya dahil et
                                       .FirstOrDefaultAsync(r => r.query_ID == reportId);

            // KONTROL 2: Rapor veritabanında var mı?
            if (report == null)
                throw new KeyNotFoundException("Silinecek rapor bulunamadı.");

            // KONTROL 3 (En önemlisi): Bu rapor herhangi bir müşteriyle ilişkili mi?
            // Eğer ilişkili müşteri varsa, silme işlemini engelle.
            if (report.Customers != null && report.Customers.Any())
                throw new InvalidOperationException("Bu rapor müşterilerle ilişkili olduğu için silinemez. Önce atamaları kaldırın.");

            _context.QueryTables.Remove(report);
            await _context.SaveChangesAsync();
            // Başarılı olunca bir şey döndürmeye gerek yok, hata olursa zaten exception fırlatacak.
        }
    }
}