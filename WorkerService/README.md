# Worker Service README

## 1️⃣ Proje Hakkında

Bu proje, bir **Worker Servis** olup, belirli aralıklarla Server üzerinden SQL sorgularını çekip, müşteri bilgisayarında bulunan **TargetDatabase** üzerinde çalıştırır.  
Aynı zamanda TCKN bazlı sorguların işlenmesini sağlar.

**Kullanılan teknolojiler:**  
- C# (.NET 6+)  
- Entity Framework Core (var olan tablolar ile çalışır, otomatik database oluşturmaz)  
- SQL Server  
- appsettings.json üzerinden konfigürasyon  

---

## 2️⃣ Çalışma Mantığı

1. Worker servis, `appsettings.json` dosyasındaki **ServerApiUrl** ve **ApiKey** bilgilerini kullanarak Server’a bağlanır.  
2. `CheckIntervalMinutes` süresi boyunca belirlenen aralıklarla Server’dan sorgular çekilir.  
3. `TargetDatabase` üzerinde sorgular çalıştırılır.  
4. Sistemdeki TCKN’ye uygun rapor ve işlemler yürütülür.  

> **Not:** Worker servis, **TargetDatabase**’in zaten var olduğunu varsayar. EF Core veya otomatik oluşturma kullanılmamaktadır.

---

## 3️⃣ Önemli Konfigürasyonlar (appsettings.json)

```json
"ClientSettings": {
    "ServerApiUrl": "https://localhost:7010", 
    "ApiKey": "Dogalkaynaksuyu-9010",
    "TargetTCKN": "12345678901",
    "CheckIntervalMinutes": 2
},
"ConnectionStrings": {
    "TargetDatabase": "Server=YOUR_SERVER_NAME; Database=CustomerReportsDb;Trusted_Connection=True;TrustServerCertificate=True;"
}
