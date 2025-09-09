using KomutIsleme.Controllers;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using ortakLibrary;
using System.Text;



var builder = WebApplication.CreateBuilder(args);



builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.PropertyNameCaseInsensitive = true;
    });




builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<LogoDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("varsayýlan")));


builder.Services.AddScoped<CustomerRepository>();
builder.Services.AddScoped<ReportRepository>();
builder.Services.AddScoped<CustomerReportRepository>();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend",
        policy => policy
            .WithOrigins("https://localhost:7006") // sadece senin web sitesi
            .AllowAnyMethod()
            .AllowAnyHeader()
            .AllowCredentials() // withCredentials için þart
        );
});






var app = builder.Build();

using (
    var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<LogoDbContext>();

    // DB yoksa oluþtur
    context.Database.EnsureCreated();

    // Eðer hiç müþteri yoksa örnek veri ekle
    if (!context.LogoInfos.Any())
    {
        // 1. Müþteri oluþtur
        var musteri = new LogoInfo
        {
            CusName = "Ahmet Yýlmaz",
            TCVKN = "12345678901"
        };

        // 2. Raporlar oluþtur
        var rapor1 = new query_table { RaporName = "Rapor1", ReportSql = "SELECT * FROM ..." };
        var rapor2 = new query_table { RaporName = "Rapor2", ReportSql = "SELECT * FROM ..." };

        // 3. Many-to-many iliþkisini kur
        musteri.Reports = new List<query_table> { rapor1, rapor2 };

        // 4. Verileri ekle ve kaydet
        context.LogoInfos.Add(musteri);
        context.SaveChanges();
    }
}




if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("AllowFrontend");

app.UseHttpsRedirection();


app.UseAuthorization();

app.MapControllers();

app.Run();
