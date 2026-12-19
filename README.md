# MySite – Katmanlı Mimari (Clean Architecture) Portfolyo ve Yönetim Paneli

Bu proje, **NTP Dönem Sonu Projesi** gereksinimlerine birebir uyacak şekilde **ASP.NET Core 8.0 MVC**, **Entity Framework Core 8 (MSSQL)** ve **FluentValidation** kullanılarak **Clean Architecture / Katmanlı Mimari** prensipleriyle geliştirilmiştir.

---

## 1. Çözüm (Solution) ve Katman Yapısı

```text
MySite (Solution)
├── MySite.Entity        → Tablo sınıfları (IEntity, BaseEntity + 7 tablo)
├── MySite.DTO           → Veri taşıma nesneleri (DTO) ve FluentValidation kuralları
├── MySite.Core          → İş kuralları, servisler, Generic Repository & Factory sözleşmeleri
├── MySite.DataProvider  → EF Core DbContext, EfRepository<T>, ProjectRepository, RepositoryFactory, Migrations
└── MySite.UI            → ASP.NET Core MVC Ziyaretçi Arayüzü + Giriş Korumalı Admin Paneli (Area)
```

### Bağımlılık (Referans) Yönü
- **MySite.Entity**: Hiçbir katmana referans vermez (en iç çekirdek).
- **MySite.DTO** → `MySite.Entity` (+ `FluentValidation`)
- **MySite.Core** → `MySite.Entity`, `MySite.DTO` (**EF Core veya SQL referansı yoktur — teknolojiden bağımsızdır**)
- **MySite.DataProvider** → `MySite.Core`, `MySite.Entity` (`Microsoft.EntityFrameworkCore.SqlServer` yalnızca bu katmandadır)
- **MySite.UI** → `MySite.Core`, `MySite.DTO` ve yalnızca Dependency Injection (`Program.cs`) kaydı için `MySite.DataProvider`

---

## 2. Veritabanı Tabloları (MSSQL – 7 Tablo)

| Tablo | Açıklama | İlişki / Kısıt |
|---|---|---|
| `About` | Hakkımda, iletişim ve sosyal medya bilgileri | Tek kayıt |
| `Category` | Proje kategorileri (Web, Mobil, Masaüstü) | `1 -> N` (`Projects`), benzersiz `Name` |
| `Project` | Portfolyo projeleri | `CategoryId` Foreign Key (`DeleteBehavior.Restrict`) |
| `Skill` | Yetenekler ve yüzdelik seviyeler | `CK_Skill_Level` (`0–100`) |
| `Experience` | İş ve eğitim geçmişi | Tarih sıralı zaman çizelgesi |
| `Message` | Ziyaretçi iletişim formundan gelen mesajlar | Okundu/Okunmadı (`IsRead`) takibi |
| `AdminUser` | Yönetim paneli kullanıcıları | `PBKDF2-SHA256` şifre özeti (`PasswordHash`) |

---

## 3. Kurulum ve Çalıştırma

### Bağlantı Cümlesi (`MySite.UI/appsettings.json`)
Varsayılan bağlantı **SQL Server Express** (`.\SQLEXPRESS`) için ayarlanmıştır:
```json
"ConnectionStrings": {
  "Default": "Server=.\\SQLEXPRESS;Database=MySiteDb;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=True"
}
```
> Bilgisayarınızda **SQL Server LocalDB** kullanmak isterseniz `Server=(localdb)\\MSSQLLocalDB;Database=MySiteDb;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=True` olarak değiştirebilirsiniz.

### Uygulamayı Çalıştırma
Uygulama ilk açılışta bekleyen **EF Core Migration**'larını otomatik uygular (`ApplyDatabaseMigrations()`), örnek (seed) verileri yükler ve varsayılan yönetici hesabını oluşturur:

```powershell
dotnet run --project MySite.UI
```

Visual Studio kullanıyorsanız:
1. `MySite.sln` dosyasını açın.
2. `MySite.UI` projesine sağ tıklayıp **Set as Startup Project** seçin.
3. **F5** ile çalıştırın.

*(İsteğe bağlı)* Komut satırından veya Package Manager Console üzerinden elle migration eklemek/uygulamak isterseniz (`MySite.UI` ve `MySite.Core` katmanlarını EF paketlerinden tamamen bağımsız tutmak için `DesignTimeDbContextFactory` `MySite.DataProvider` içindedir):
```powershell
dotnet tool run dotnet-ef database update --project MySite.DataProvider --startup-project MySite.DataProvider
```

### Varsayılan Yönetim Paneli Giriş Bilgileri
- **Adres:** `/Admin` (veya `/Admin/Auth/Login`)
- **Kullanıcı Adı:** `admin`
- **Şifre:** `Admin123!` *(giriş yaptıktan sonra panelden değiştirilebilir)*

---

## 4. Teslim Öncesi Kontrol Listesi Karşılıkları

- [x] **Solution & Proje İsimleri:** `MySite.sln` altında `MySite.Entity`, `MySite.DTO`, `MySite.Core`, `MySite.DataProvider`, `MySite.UI`
- [x] **MSSQL & En Az 4–5 Tablo + Foreign Key:** 7 tablo + `Category (1) -> (N) Project` yabancı anahtar ilişkisi
- [x] **Abstract / Concrete Klasörleri:** Tüm katmanlarda arayüz/soyut sınıflar `Abstract`, somut sınıflar `Concrete` klasöründe
- [x] **Generic Repository:** `IRepository<T>` (`MySite.Core/Abstract`) ve `EfRepositoryBase<T>` / `EfRepository<T>` (`MySite.DataProvider`)
- [x] **IDisposable & Açıklama Yorumu:** `EfRepositoryBase<T>` üzerinde `Dispose()` metodu, `//` açıklama yorumları ve servislerde `using var repo = ...` kullanımı
- [x] **Factory Design Pattern & Açıklama Yorumu:** `IRepositoryFactory` + `RepositoryFactory` sınıfı ve `//` açıklama yorumları
- [x] **Teknolojiden Bağımsızlık:** `MySite.Core` ve `MySite.UI` controller/servislerinde EF Core veya SQL kodu bulunmaz
- [x] **FluentValidation (try-catch yerine):** Tüm ekleme/güncelleme/giriş DTO'ları için `MySite.DTO/Validators` altında doğrulayıcılar ve `ServiceResult` yapısı
- [x] **Ziyaretçi & Admin Paneli:** Ziyaretçi vitrin sayfaları (`Ana Sayfa`, `Hakkımda`, `Projeler`, `Yetenekler`, `İletişim`) + Cookie Auth (`[Authorize]`) korumalı Admin CRUD ekranları
