# Doc-A — Rubrik ve Kod Kanıtları

| Rubrik başlığı | Projedeki kanıt |
| --- | --- |
| Project Creation | `Projects/BlazorApp2472/BlazorApp2472.csproj`, `Program.cs`, `Properties/launchSettings.json` |
| Entity Framework | `Core/DbContexts/XDbContext.cs`, `Data/ApplicationDbContext.cs`, `Migrations/AppDb`, `Migrations/XDb`, `Components/Pages/Inventory/EF` |
| Database Architecture | `Core/DbModels`, `Core/DbProviders`, `Core/UnitOfWorks`; SQL yordamları `DbScripts/BlazorApp2472` altında |
| Shared Components | `Components/XComponents` ve `Components/EFComponents`; tablo, form, filtre, sıralama ve sayfalama bileşenleri |
| Modals | `Core/Modals`, `Components/XComponents/XModal.razor`, `Components/Pages/Inventory/StockItems_Modals.razor` |
| Persistent Files | `Core/FileStorage/ExternalFileStorageService.cs`; yüklenen dosyalar `Files/BlazorApp2472A` altında |
| Logging | `Core/Logging`, `Components/Pages/Logs`, `DbScripts/BlazorApp2472/07_1_Create_Table_Logs_Logs_Trigger.sql` |
| User and Role Management | `Core/IdentityManagement`, `Components/Pages/Manage/Users.razor`, `Roles.razor`, `UserRoles.razor` |
| Navigation and Authorization | `Core/Navigation`, `Components/Layout/NavMenu.razor`, `InitData/App_Data/NavMenuItems.json`, sayfa bazlı `[NavMenuAuthorize]` |
| Localization (RESX) | `Core/Resources/ResourceX*.resx`, `Components/Layout/LanguageSelectorResx.razor` |
| Localization (JSON) | `Core/Localization`, `Files/BlazorApp2472A/Languages`, `Components/Layout/LanguageSelectorJson.razor` |
| API Services | `Core/ApiServices`, `Controllers`, `Components/Pages/Inventory/StockItems_Api.razor`, `Shelves_Api.razor` |
| File Upload | `Core/FileStorage/UploadFileService.cs`, `XEntityImageUpload.razor`, `StockItems_UploadFile.razor` |
| Reports | `Core/Reports`, `Components/Pages/Inventory/StockItems_Reports.razor` (PDF/CSV) |
| Charts (ChartJS) | `Components/Pages/Inventory/StockItems_Count_Charts_JS.razor`, `Components/XComponents/XCharts/XChartJS.razor` |
| Charts (ScottPlot) | `Core/Charts/ScottPlotChartService.cs`, `StockItems_Count_Charts_ScottPlot.razor`, `XChartScottPlot.razor` |
| Docker | `Projects/BlazorApp2472/Dockerfile`, `docker-compose.yml`, `.dockerignore`, `docker-entrypoint.sh`; A `8072`, B `8073` |
| Database shrink, backup and restore | `DbScripts/BlazorApp2472/16_1_Shrink_Database.sql`, `16_2_Backup_Database.sql`, `16_3_Restore_Database.sql`; kullanım açıklaması Doc-B'de |

## Uygulama içi demo adresleri

| Özellik | Adres |
| --- | --- |
| Raflar ve ortak veri tablosu | `/shelves` |
| Stok kayıtları ve ortak veri tablosu | `/stock-items` |
| EF ekranları | `/ef-shelves`, `/ef-stock-items` |
| Modal formlar | `/stock-items-modals` |
| Log ekranları | `/logs_file`, `/logs_db`, `/logs_trigger` |
| Kullanıcı, rol ve menü yönetimi | `/manage/users`, `/manage/nav-menu-items` |
| JSON dil dosyaları | `/manage/languages` |
| API ekranları | `/shelves-api`, `/stock-items-api` |
| Dosya yükleme | `/stock-items-upload` |
| API servisleri | `/shelves-api`, `/stock-items-api` |
| Rapor | `/stock-items-reports` |
| Chart.js ve ScottPlot | `/stock-items-charts-js`, `/stock-items-charts-scottplot` |

## Yerel ve doküman kontrolü

- Yerel başlatma ve demo sırası: [Local Setup](Local%20Setup.md)
- Veritabanı küçültme, yedek ve geri yükleme: [Doc-B Database Operations](Doc-B%20Database%20Operations.md)
- Veritabanı betikleri SQL Server içindir. SQL betikleri çalıştırılırken uygulama işlemlerinin ve açık veritabanı oturumlarının durumu Doc-B'deki sıraya göre yönetilmelidir.
