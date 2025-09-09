using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System.Net.Http.Json;
using System.Text.Json;
using WorkerService1.Data;
using WorkerService1.DTO;// DTO'larýnýzýn namespace'i

namespace ClientServiceApp
{
    public class Worker : BackgroundService
    {
        private readonly ILogger<Worker> _logger;
        private readonly IServiceProvider _serviceProvider;
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly string _serverApiUrl;
        private readonly string _targetTckn;
        private readonly int _checkIntervalMinutes;
        private readonly string _targetDatabaseConnectionString;

        public Worker(ILogger<Worker> logger, IServiceProvider serviceProvider, IHttpClientFactory httpClientFactory, IConfiguration configuration)
        {
            _logger = logger;
            _serviceProvider = serviceProvider;
            _httpClientFactory = httpClientFactory;

            _serverApiUrl = configuration["ClientSettings:ServerApiUrl"];
            _targetTckn = configuration["ClientSettings:TargetTCKN"];
            _checkIntervalMinutes = configuration.GetValue<int>("ClientSettings:CheckIntervalMinutes", 5);
            _targetDatabaseConnectionString = configuration.GetConnectionString("TargetDatabase");
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("Otomatik Rapor Kontrol Servisi baþlatýldý. Hedef TCKN: {tckn}", _targetTckn);

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    await CheckAndProcessReportsForClientAsync(stoppingToken);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Ana görev döngüsünde beklenmedik bir hata oluþtu.");
                }

                _logger.LogInformation("Sonraki kontrol için {minutes} dakika bekleniyor.", _checkIntervalMinutes);
                await Task.Delay(TimeSpan.FromMinutes(_checkIntervalMinutes), stoppingToken);
            }
        }

        private async Task CheckAndProcessReportsForClientAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("'{tckn}' için sunucudan raporlar kontrol ediliyor...", _targetTckn);

            try
            {
                var requestData = new { TCVKN = _targetTckn };
                var content = new StringContent(JsonSerializer.Serialize(requestData), System.Text.Encoding.UTF8, "application/json");

                var httpClient = _httpClientFactory.CreateClient();
                httpClient.DefaultRequestHeaders.Add("X-API-Key", "Dogalkaynaksuyu-9010");

                var response = await httpClient.PostAsync($"{_serverApiUrl}/api/ClientAccess/getreports", content, stoppingToken);

                if (response.IsSuccessStatusCode)
                {
                    var reportsResponse = await response.Content.ReadFromJsonAsync<ReportsResponseDto>(new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                    if (reportsResponse?.Reports == null || !reportsResponse.Reports.Any())
                    {
                        _logger.LogInformation("Sunucudan çalýþtýrýlacak rapor bulunamadý.");
                        // Rapor olmasa bile istemci bilgisini güncelleyebiliriz.
                    }
                    else
                    {
                        _logger.LogInformation("Sunucuda {count} adet rapor bulundu ve çalýþtýrýlacak.", reportsResponse.Reports.Count);
                    }

                    // --- DEÐÝÞÝKLÝK: Veritabaný iþlemleri basitleþtirildi ---
                    using var scope = _serviceProvider.CreateScope();
                    var dbContext = scope.ServiceProvider.GetRequiredService<ClientDbContext>();

                    // DEÐÝÞÝKLÝK: Include kaldýrýldý, çünkü LocalReports artýk yok.
                    var localClient = await dbContext.Clients
                        .FirstOrDefaultAsync(c => c.TCKN == _targetTckn, stoppingToken);

                    if (localClient == null)
                    {
                        localClient = new ClientInfo { MusteriAdi = reportsResponse.CustomerName, TCKN = _targetTckn };
                        dbContext.Clients.Add(localClient);
                        _logger.LogInformation("Yerel veritabanýnda yeni istemci '{name}' oluþturuldu.", reportsResponse.CustomerName);
                    }

                    // --- DEÐÝÞÝKLÝK: Raporlarý veritabanýna kaydetme mantýðý tamamen kaldýrýldý ---
                    // Artýk yeni rapor kontrolü ve kaydý yapmýyoruz.

                    localClient.LastCheckedAt = DateTime.UtcNow;
                    localClient.LastReportCount = reportsResponse?.Reports?.Count ?? 0;

                    await dbContext.SaveChangesAsync(stoppingToken);
                    _logger.LogInformation("Yerel istemci durumu güncellendi.");

                    // --- DEÐÝÞÝKLÝK: Raporlar doðrudan API yanýtýndan çalýþtýrýlýyor ---
                    if (reportsResponse?.Reports != null && reportsResponse.Reports.Any())
                    {
                        // Server'dan gelen DTO listesini doðrudan Execute metoduna gönderiyoruz.
                        await ExecuteAllReportsAsync(reportsResponse.Reports, stoppingToken);
                    }
                }
                else
                {
                    _logger.LogError("Sunucudan raporlar alýnýrken hata oluþtu. Durum kodu: {statusCode}, Yanýt: {responseBody}", response.StatusCode, await response.Content.ReadAsStringAsync());
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Raporlarý kontrol etme ve iþleme sýrasýnda bir hata oluþtu.");
            }
        }

        // --- DEÐÝÞÝKLÝK: Metodun adý ve parametresi güncellendi ---
        // Artýk LocalReport yerine sunucudan gelen DTO tipini (örneðin ServerReportDto) alýyor.
        // DTO'nuzun tam adýný buraya yazmalýsýnýz.
        private async Task ExecuteAllReportsAsync(IEnumerable<WorkerService1.DTO.ReportDto> reports, CancellationToken stoppingToken)
        {
            _logger.LogInformation("--- Sunucudan gelen raporlar (SQL Sorgularý) çalýþtýrýlýyor ---");
            _logger.LogInformation("Hedef Veritabaný: {connection}", _targetDatabaseConnectionString);

            foreach (var report in reports)
            {
                try
                {
                    using var connection = new SqlConnection(_targetDatabaseConnectionString);
                    await connection.OpenAsync(stoppingToken);

                    // DEÐÝÞÝKLÝK: DTO'dan gelen ReportQuery/RaporName alaný kullanýlýyor.
                    _logger.LogInformation("ÇALIÞTIRILAN SORGU: {query}", report.RaporName);

                    // DEÐÝÞÝKLÝK: DTO'dan gelen ReportSql alaný kullanýlýyor.
                    using var command = new SqlCommand(report.ReportSql, connection);

                    object result = await command.ExecuteScalarAsync(stoppingToken);

                    if (result != null)
                    {
                        _logger.LogInformation("Sorgu sonucu: {result}", result);
                    }
                    else
                    {
                        _logger.LogInformation("Sorgu bir sonuç döndürmedi (veya sonuç NULL).");
                    }
                }
                catch (Exception ex)
                {
                    // DEÐÝÞÝKLÝK: DTO'dan gelen ReportSql alaný log'lanýyor.
                    _logger.LogError(ex, "Sorgu çalýþtýrýlýrken hata oluþtu: {query}", report.ReportSql);
                }
            }
            _logger.LogInformation("--- Rapor çalýþtýrma tamamlandý ---");
        }
    }
}