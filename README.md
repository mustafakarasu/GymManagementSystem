# GymManagementSystem - Spor Salonu Yönetim Bilgi Sistemi

Bu proje, Yazılım Mühendisliği dersi kapsamında geliştirilen ASP.NET Core MVC tabanlı bir Spor Salonu Yönetim Bilgi Sistemi uygulamasıdır.

Sistem; üye yönetimi, abonelik paketleri, abonelik başlatma, ödeme takibi, sağlık raporu kontrolü ve spor aleti bakım/tamir kayıtlarını yönetmek için hazırlanmıştır. Proje tek geliştirici tarafından yapılmış, buna rağmen rapordaki analiz ve tasarım çıktılarıyla uyumlu olacak şekilde katmanlı mimariyle geliştirilmiştir.

## İçindekiler

- [Kullanılan Teknolojiler](#kullanılan-teknolojiler)
- [Proje Yapısı](#proje-yapısı)
- [Ana Modüller](#ana-modüller)
- [Rapor, Diyagram ve Sunum Dosyaları](#rapor-diyagram-ve-sunum-dosyaları)
- [Kurulum Öncesi Gereksinimler](#kurulum-öncesi-gereksinimler)
- [Projeyi Çalıştırma](#projeyi-çalıştırma)
- [Docker ile Çalıştırma](#docker-ile-çalıştırma)
- [Testleri Çalıştırma](#testleri-çalıştırma)
- [Demo Kullanım Sırası](#demo-kullanım-sırası)
- [SQL Server Management Studio ile Bağlanma](#sql-server-management-studio-ile-bağlanma)

## Kullanılan Teknolojiler

- ASP.NET Core MVC (.NET 8)
- C#
- Entity Framework Core
- SQL Server
- Docker
- Docker Compose
- xUnit
- Katmanlı Mimari

## Proje Yapısı

```text
GymManagementSystem/
├── src/
│   ├── GymManagementSystem.Domain
│   ├── GymManagementSystem.Application
│   ├── GymManagementSystem.Infrastructure
│   └── GymManagementSystem.Web
├── tests/
│   └── GymManagementSystem.Tests
├── docs/
│   ├── Mustafa_Karasu-Spor_Salonu_Yonetim_Bilgi_Sistemi_Rapor.pdf
│   ├── GymManagementSystem_Final_Sunum.pptx
│   ├── Diyagramlar/
│   ├── Ekran_Goruntuleri/
│   └── Kod_Ciktilari/
├── docker-compose.yml
├── .env.example
├── .dockerignore
├── .gitignore
├── GymManagementSystem.sln
└── README.md
```

### Katmanlar

| Katman | Sorumluluk |
| --- | --- |
| `GymManagementSystem.Domain` | Entity sınıfları, enum yapıları ve temel domain davranışları burada bulunur. EF Core veya Data Annotation içermez. |
| `GymManagementSystem.Application` | Application servisleri, servis arayüzleri, repository arayüzleri ve `IUnitOfWork` arayüzü burada bulunur. İş kuralları bu katmanda uygulanır. |
| `GymManagementSystem.Infrastructure` | EF Core `DbContext`, entity configuration dosyaları, migration dosyaları, repository implementasyonları ve `UnitOfWork` implementasyonu burada bulunur. |
| `GymManagementSystem.Web` | ASP.NET Core MVC controller, ViewModel ve Razor View dosyaları burada bulunur. Controller'lar doğrudan Application servislerini kullanır. |
| `GymManagementSystem.Tests` | xUnit testleri ve test amaçlı fake repository sınıfları burada bulunur. Testler SQL Server veya Docker gerektirmez. |

## Ana Modüller

- Üye yönetimi
- Abonelik paketleri
- Abonelik başlatma
- Ödeme takibi
- Sağlık raporu kontrolü
- Spor aleti bakım/tamir kayıtları

## Mimari Kararlar

- ASP.NET Core MVC kullanılmıştır.
- Web API oluşturulmamıştır.
- ConsoleApp oluşturulmamıştır.
- Production tarafında in-memory repository kullanılmamıştır.
- Veriler SQL Server veritabanında saklanır.
- SQL Server Docker container içinde çalışır.
- SQL Server verileri Docker volume ile kalıcı tutulur.
- EF Core sadece Infrastructure katmanında kullanılmıştır.
- Controller içinde business logic yazılmamıştır.
- Controller'lar doğrudan Application servislerini kullanır.
- Repository arayüzleri Application katmanında, EF Core implementasyonları Infrastructure katmanındadır.

## Rapor, Diyagram ve Sunum Dosyaları

Proje raporu ve teslim destek dosyaları `docs/` klasörü altındadır.

| Dosya/Klasör | Açıklama |
| --- | --- |
| `docs/Mustafa_Karasu-Spor_Salonu_Yonetim_Bilgi_Sistemi_Rapor.pdf` | Proje raporunun PDF hali. |
| `docs/GymManagementSystem_Final_Sunum.pptx` | Sunumda kullanılabilecek PowerPoint dosyası. |
| `docs/Diyagramlar/` | Use-case, class, ER, sequence ve activity diyagramları. |
| `docs/Ekran_Goruntuleri/` | Çalışan MVC uygulamasından alınmış ekran görüntüleri. |
| `docs/Kod_Ciktilari/` | Kod parçaları, build/test çıktıları ve Docker çıktıları. |

## Kurulum Öncesi Gereksinimler

Projeyi çalıştıracak bilgisayarda aşağıdakiler kurulu olmalıdır:

- .NET 8 SDK
- Docker Desktop
- SQL Server Management Studio (zorunlu değil, veritabanını incelemek için önerilir)
- EF Core CLI aracı

EF Core CLI yüklü değilse:

```powershell
dotnet tool install --global dotnet-ef
```

Yüklü olup olmadığını kontrol etmek için:

```powershell
dotnet ef --version
```

## Ortam Dosyası

GitHub'a gerçek `.env` dosyası gönderilmemelidir. Bu nedenle `.env.example` dosyası verilmiştir.

Projeyi ilk çalıştırmadan önce kök dizinde şu işlem yapılmalıdır:

```powershell
copy .env.example .env
```

Örnek `.env` içeriği:

```env
MSSQL_SA_PASSWORD=YourStrongPassword_123!
MSSQL_PID=Developer
ASPNETCORE_ENVIRONMENT=Development
SQLSERVER_PORT=1433
WEB_PORT=8080
```

Not: Local `appsettings.json` içinde geliştirme için `GymPass_2026!Strong` şifresi kullanılmıştır. Docker ile çalıştırırken `.env` içindeki `MSSQL_SA_PASSWORD` değeri kullanılır. Hoca veya kullanıcı isterse `.env` içindeki şifreyi `GymPass_2026!Strong` yaparak local ayarla aynı tutabilir.

## Projeyi Çalıştırma

Aşağıdaki komutlar proje kök dizininde çalıştırılmalıdır:

```powershell
cd C:\Users\musta\Desktop\GymManagementSystem
```

Bağımlılıkları yükle:

```powershell
dotnet restore
```

Projeyi derle:

```powershell
dotnet build
```

Sadece SQL Server container'ını başlat:

```powershell
docker compose up -d sqlserver
```

Veritabanını migration ile oluştur/güncelle:

```powershell
dotnet ef database update --project src/GymManagementSystem.Infrastructure --startup-project src/GymManagementSystem.Web
```

MVC uygulamasını local çalıştır:

```powershell
dotnet run --project src/GymManagementSystem.Web
```

Terminalde görünen localhost adresi tarayıcıda açılır. Genellikle şu adreslerden biri olur:

```text
https://localhost:xxxx
http://localhost:xxxx
```

Local çalıştırmada uygulama `src/GymManagementSystem.Web/appsettings.json` içindeki bağlantı bilgisini kullanır:

```text
Server=localhost,1433;Database=GymManagementDb;User Id=sa;Password=GymPass_2026!Strong;Encrypt=True;TrustServerCertificate=True;MultipleActiveResultSets=true
```

## Docker ile Çalıştırma

Tüm sistemi Docker Compose ile çalıştırmak için:

```powershell
docker compose up --build
```

Web uygulaması şu adresten açılır:

```text
http://localhost:8080
```

Docker ortamında Web container, SQL Server'a `localhost` ile değil Docker network içindeki `sqlserver` servis adıyla bağlanır:

```text
Server=sqlserver,1433;Database=GymManagementDb;User Id=sa;Password=${MSSQL_SA_PASSWORD};Encrypt=True;TrustServerCertificate=True;MultipleActiveResultSets=true
```

Container'ları durdurmak için:

```powershell
docker compose down
```

Container ve SQL Server volume verilerini tamamen silmek için:

```powershell
docker compose down -v
```

`docker compose down -v` komutu SQL Server volume'ünü de sileceği için veritabanındaki kayıtlar silinir.

## Testleri Çalıştırma

```powershell
dotnet test
```

Testler SQL Server veya Docker gerektirmez. Application servisleri test edilirken yalnızca test projesi içinde bulunan fake repository sınıfları kullanılır.

## Migration Komutları

Yeni migration oluşturmak için:

```powershell
dotnet ef migrations add MigrationAdi --project src/GymManagementSystem.Infrastructure --startup-project src/GymManagementSystem.Web --output-dir Persistence/Migrations
```

Veritabanını güncellemek için:

```powershell
dotnet ef database update --project src/GymManagementSystem.Infrastructure --startup-project src/GymManagementSystem.Web
```

Migration dosyaları `src/GymManagementSystem.Infrastructure/Persistence/Migrations` altında tutulur.

## Demo Kullanım Sırası

Uygulama ilk açıldığında aşağıdaki sırayla veri girilmesi önerilir:

1. Abonelik paketi oluştur.
2. Üye oluştur.
3. Üye için sağlık raporu oluştur.
4. Sağlık raporunu onayla.
5. Üyeye abonelik başlat.
6. Ödeme oluştur.
7. Ödemeyi ödendi olarak işaretle.
8. Spor aleti oluştur.
9. Bakım/tamir kaydı oluştur.

### Örnek Demo Verileri

Abonelik paketi:

- Name: `Aylık Paket`
- Description: `30 günlük standart üyelik`
- Price: `750`
- DurationInDays: `30`

Üye:

- FirstName: `Ali`
- LastName: `Yılmaz`
- PhoneNumber: `05550000000`
- Email: `ali@example.com`
- BirthDate: `2000-01-01`

Sağlık raporu:

- Member: `Ali Yılmaz`
- ReportDate: bugünün tarihi
- ExpireDate: bugünden 1 yıl sonrası
- Description: `Spor yapmaya uygundur.`

Ödeme:

- Amount: `750`
- PaymentMethod: `Nakit`
- Description: `İlk ödeme`

Spor aleti:

- Name: `Koşu Bandı`
- SerialNumber: `KB-001`
- PurchaseDate: bugünün tarihi

Bakım/tamir kaydı:

- Equipment: `Koşu Bandı`
- MaintenanceDate: bugünün tarihi
- Description: `İlk bakım kontrolü`
- Cost: `250`

## Önemli İş Kuralları

- Abonelik başlatmak için üye aktif olmalıdır.
- Abonelik başlatmak için abonelik paketi aktif olmalıdır.
- Abonelik başlatmak için üyenin onaylı ve geçerli sağlık raporu olmalıdır.
- Ödeme tutarı sıfırdan büyük olmalıdır.
- Bakım/tamir maliyeti negatif olamaz.
- Silme işlemlerinde soft delete yaklaşımı kullanılır.
- Cascade delete kullanılmaz; ilişkili kayıtların yanlışlıkla silinmesi engellenir.

## SQL Server Management Studio ile Bağlanma

SQL Server container çalışırken SSMS üzerinden bağlantı:

```text
Server name: localhost,1433
Authentication: SQL Server Authentication
Login: sa
Password: .env veya appsettings.json içindeki SA şifresi
Trust Server Certificate: işaretlenebilir
```

Veritabanı adı:

```text
GymManagementDb
```

Beklenen tablolar:

- `Members`
- `SubscriptionPlans`
- `Subscriptions`
- `Payments`
- `HealthReports`
- `Equipments`
- `EquipmentMaintenanceRecords`
