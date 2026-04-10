# GH.ExamSuite — Güvence Hesabı Yazılım Yetkinlik Sınavı

Bu çözüm, Onion Architecture prensiplerine uygun olarak iki ayrı MVC web uygulaması içerir:

- Soru 1 (EventManagement): GH.WebUI — Yerel veritabanı (SQLite) ile Etkinlik Yönetimi
- Soru 2 (GoRestManagement): GH.GoRestWebUI — Harici GoRest API ile kullanıcı yönetimi

## Mimari ve Katmanlar

- Domain (Merkez): Varlıklar ve Repository arayüzleri (harici bağımlılık yok)
- Application: Servis arayüzleri/implementasyonları, DTO’lar, AutoMapper profilleri, FluentValidation
- Infrastructure: EF Core DbContext, Repository/UnitOfWork implementasyonları, sorgular, GoRest servis implementasyonu
- WebUI: MVC Controller/View; yalnızca Application arayüzlerini kullanır

Temel teknoloji yığını: .NET 9, ASP.NET Core MVC, Entity Framework Core (SQLite), AutoMapper, FluentValidation, jQuery.

## Gereksinimler

- .NET SDK 9.0+

## Kurulum

```bash
dotnet restore
dotnet build GH.ExamSuite.slnx
```

Veritabanı (SQLite) ilk çalıştırmada otomatik oluşturulur.

## Çalıştırma

### Soru 1 — EventManagement (GH.WebUI)

```bash
dotnet run --project GH.WebUI/GH.WebUI.csproj --urls http://localhost:5010
```

Uygulama: http://localhost:5010

### Soru 2 — GoRestManagement (GH.GoRestWebUI)

Önce appsettings içine GoRest API bilgilerinizi girin (aşağıdaki Yapılandırma bölümüne bakın), ardından:

```bash
dotnet run --project GH.GoRestWebUI/GH.GoRestWebUI.csproj --urls http://localhost:5011
```

Uygulama: http://localhost:5011

## Yapılandırma

### GH.WebUI/appsettings.json

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Data Source=app.db"
  }
}
```

### GH.GoRestWebUI/appsettings.json

```json
{
  "GoRest": {
    "BaseUrl": "https://gorest.co.in/public/v2/",
    "ApiToken": "BURAYA_TOKEN"
  },
  "ConnectionStrings": {
    "DefaultConnection": "Data Source=app.db"
  }
}
```

GoRest üzerinde POST/PUT/DELETE yapabilmek için geçerli bir API Token gereklidir.

## Soru 1 — Etkinlik Yönetimi Özellikleri

- Event ↔ Participant arasında Many-to-Many ilişki (EventParticipant)
- Etkinlik oluşturma formu: başlık, tarih, yer, ayrıntılar + mevcut katılımcıları checkbox ile seçme
- Detay sayfasında katılımcı ekleme/çıkarma işlemleri AJAX ile gerçekleşir (sayfa yenilenmez)
- Doğrulama: FluentValidation (server) ve jQuery Unobtrusive (client); Türkçe hata mesajları
- Repository + UnitOfWork, DTO-only Controller, AutoMapper ile dönüşümler

Başlıca dosyalar:

- Domain modelleri: `GH.Domain/Entities/*`
- DbContext: `GH.Infrastructure/Data/AppDbContext.cs`
- Servisler: `GH.Application/Services/*`
- Controller’lar: `GH.WebUI/Controllers/*`
- Görünümler: `GH.WebUI/Views/*`
- AJAX script’i: `GH.WebUI/wwwroot/js/event-management.js`

## Soru 2 — GoRest Yönetimi Özellikleri

- GoRest kullanıcılarını listeleme, ekleme, güncelleme, silme (CRUD) — hepsi AJAX ile
- History API ile sayfa parametreleri (page, userId) ve tarayıcı geçmişi desteklenir
- Ortak yanıt sözleşmesi (ServiceResponse) ile hata ve başarı durumları tek formatta

Başlıca dosyalar:

- GoRest Servis: `GH.Infrastructure/GoRest/GoRestUserService.cs`
- Controller: `GH.GoRestWebUI/Controllers/GoUsersController.cs`
- Görünümler: `GH.GoRestWebUI/Views/GoUsers/*`
- AJAX script’i: `GH.GoRestWebUI/wwwroot/js/gorest-admin.js`

## ServiceResponse Sözleşmesi

Tüm Application servisleri Controller’a ServiceResponse veya ServiceResponse<T> döner:

```json
// Başarılı örnek
{
  "isSuccess": true,
  "message": "İşlem başarılı.",
  "errors": [],
  "data": { ... } // T tipindeki veri
}
```

```json
// Hatalı örnek
{
  "isSuccess": false,
  "message": "Hata oluştu.",
  "errors": ["Açıklayıcı hata mesajı"],
  "data": null
}
```

Bu sayede MVC sayfaları ve AJAX yanıtları ortak bir iletişim formatını kullanır.

## Front-End Entegrasyonu

- GH.WebUI: `event-management.js`
  - Etkinlik detay sayfasında katılımcı ekleme/çıkarma isteklerini AJAX ile gönderir
  - ServiceResponse’a göre HTML’i (partial render sonucu) günceller
- GH.GoRestWebUI: `gorest-admin.js`
  - Liste sayfaları (page), seçili kullanıcı (userId) için History API kullanımını yönetir
  - CRUD işlemlerini ServiceResponse’a göre başarı/hata akışıyla işler

Her iki projede de script dosyaları Razor view’larda `@section Scripts` ile yüklenir.

## AutoMapper ve Validasyon

- AutoMapper profilleri: `GH.Application/Mapping/MappingProfile.cs`
  - Event → EventDetailsDto map’inde katılımcılar null ise boş listeye düşürülür ve isme göre sıralanır
  - EventParticipant → EventAttendeeDto map’i Participant navigasyonundan bilgileri alır
- FluentValidation kuralları: `GH.Application/Validators/*`
  - Türkçe hata mesajları ile hem server-side hem client-side doğrulama

## Notlar ve Öneriler

- Veritabanı şema yönetimi EnsureCreated ile sağlanır; dilerseniz EF Core Migrations’a geçebilirsiniz.
- GoRest tarafında 4xx/5xx hata durumlarında ServiceResponse.Errors üzerinden kullanıcıya bilgilendirme yapılır.

## Komut Özeti

```bash
# Derleme
dotnet build GH.ExamSuite.slnx

# Soru 1 — EventManagement
dotnet run --project GH.WebUI/GH.WebUI.csproj --urls http://localhost:5010

# Soru 2 — GoRestManagement
dotnet run --project GH.GoRestWebUI/GH.GoRestWebUI.csproj --urls http://localhost:5011
```

---

Her iki proje de Onion Architecture’a, DTO-only Controller yaklaşımına ve ortak ServiceResponse sözleşmesine uygun olacak şekilde yapılandırılmıştır. İhtiyaç halinde UI/UX, logging ve migration konularında genişletme yapılabilir.

