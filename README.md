# Sunucu-İstemci Servis ve Web Uygulaması

Bu proje, **sunucu-istemci mimarisi** ile geliştirilmiş üç ayrı bileşenden oluşmaktadır.  
Amaç, merkezi bir veritabanı yönetimi sağlamak ve istemci tarafındaki servislerin düzenli aralıklarla verilerle etkileşim kurmasını sağlamaktır.

---

## 📌 Proje Bileşenleri

### 1️⃣ ServerService

- SQL Server veritabanı ile haberleşen sunucu tarafı servisi.
- EF Core **Code First** yaklaşımıyla veritabanı yönetimi yapılmaktadır.
- İstemci (WorkerService) servislerine gerekli verileri sağlar.

### 2️⃣ WorkerService

- Müşteri bilgisayarında çalışan servis.
- Her **2 saniyede bir** sunucuya bağlanarak, ilgili müşterinin **TCKN’sine özel** sorguları çeker ve çalıştırır.
- Arka planda sürekli aktif kalarak otomatik veri senkronizasyonu sağlar.
- **Önemli:** WorkerService, hedef veritabanının (TargetDatabase) önceden oluşturulmuş olmasını gerektirir.

### 3️⃣ WebApp (ASP.NET)

- **ASP.NET (Razor Pages, cshtml)** kullanılarak geliştirilmiş web uygulaması.
- Kullanıcıların veritabanı üzerinde **CRUD (Create, Read, Update, Delete)** işlemleri yapmasına olanak tanır.
- Kullanıcı dostu arayüz ile verilerin yönetimini kolaylaştırır.

---

## 🛠️ Kullanılan Teknolojiler

- **C# / .NET 6+**
- **ASP.NET (Razor Pages, cshtml)**
- **Entity Framework Core (Code First)**
- **SQL Server**
- **Visual Studio 2022**

---

## 🚀 Kurulum

1. **Projeyi klonlayın:**

```bash
git clone https://github.com/betulsazak/Worker-Service-Data-Sync

```
