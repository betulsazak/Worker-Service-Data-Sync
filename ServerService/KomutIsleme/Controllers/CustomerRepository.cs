using KomutIsleme.Controllers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ortakLibrary;

namespace KomutIsleme.Controllers
{
    public class CustomerRepository
    {
        private readonly LogoDbContext _context;

        public CustomerRepository(LogoDbContext context)
        {
            _context = context;
        }

        // Tüm müşterileri getir
        public async Task<List<LogoInfo>> GetAllCustomersAsync()
        {
            return await _context.LogoInfos.ToListAsync();
        }

        // ID'ye göre müşteri getir
        public async Task<LogoInfo?> GetLogoInfoAsync(int customerId)
        {
            return await _context.LogoInfos.FirstOrDefaultAsync(c => c.cus_ID == customerId);
        }

        // yeni müşteri ekle
        public async Task<LogoInfo> AddCustomerAsync(LogoInfo customer)
        {
            if (string.IsNullOrWhiteSpace(customer.TCVKN))
                throw new ArgumentException("TCVKN boş olamaz.");

            // Duplicate kontrolü
            if (await _context.LogoInfos.AnyAsync(c => c.TCVKN == customer.TCVKN))
                throw new InvalidOperationException("Bu TCVKN zaten kayıtlı.");

            if (string.IsNullOrWhiteSpace(customer.CusName))
                throw new ArgumentException("Müşteri adı boş olamaz.");

            _context.LogoInfos.Add(customer);
            await _context.SaveChangesAsync();
            return customer;
        }

        // müşteri güncelle
        public async Task<LogoInfo> UpdateCustomerAsync(LogoInfo customer)
        {
            var existing = await _context.LogoInfos.FindAsync(customer.cus_ID);
            if (existing == null)
                throw new KeyNotFoundException("Müşteri bulunamadı.");

            if (string.IsNullOrWhiteSpace(customer.CusName))
                throw new ArgumentException("Müşteri adı boş olamaz.");

            if (string.IsNullOrWhiteSpace(customer.TCVKN))
                throw new ArgumentException("TCVKN boş olamaz.");

            // Eğer TCVKN değişmişse duplicate kontrolü yap
            if (existing.TCVKN != customer.TCVKN &&
                await _context.LogoInfos.AnyAsync(c => c.TCVKN == customer.TCVKN))
            {
                throw new InvalidOperationException("Bu TCVKN başka bir müşteri tarafından kullanılıyor.");
            }

            // Güncelle
            existing.CusName = customer.CusName;
            existing.TCVKN = customer.TCVKN;

            await _context.SaveChangesAsync();
            return existing;
        }

        // müşteri sil
        public async Task<bool> DeleteCustomerAsync(int customerId)
        {
            var customer = await _context.LogoInfos
                                         .Include(c => c.Reports)
                                         .FirstOrDefaultAsync(c => c.cus_ID == customerId);

            if (customer == null)
                throw new KeyNotFoundException("Müşteri bulunamadı.");

            // Eğer bağlı raporlar varsa silme
            if (customer.Reports != null && customer.Reports.Any())
                throw new InvalidOperationException("Bu müşteri raporlarla ilişkili olduğu için silinemez.");

            _context.LogoInfos.Remove(customer);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<LogoInfo?> GetCustomerByTcknAsync(string tckn)
        {
            if (string.IsNullOrWhiteSpace(tckn))
                return null;

            return await _context.LogoInfos.FirstOrDefaultAsync(c => c.TCVKN == tckn);
        }


    }
}
