# BlazorApp2472 — Local Setup

## Proje

**Depo Raf Sayım ve Yönetim Sistemi** için ASP.NET Core Blazor uygulaması. Proje SQL Server ile çalışır; EF Core, Identity, API uçları, kalıcı dosya alanı ve Docker ayarları içerir.

## Yerel çalıştırma

1. .NET 8 SDK'yı ve SQL Server erişimini hazırla. Yerel bağlantı `Projects/BlazorApp2472/appsettings.json` içindeki `DefaultConnection` ayarını kullanır; SQL Server'da `BlazorApp2472` veritabanı çevrimiçi olmalıdır.
2. İlk kurulumda terminali proje klasöründe açıp iki bağlamın migrasyonlarını uygula:

   ```powershell
   cd Projects/BlazorApp2472
   dotnet ef database update --context ApplicationDbContext
   dotnet ef database update --context XDbContext
   ```

3. SQL Server'da `DbScripts/BlazorApp2472` betiklerini sırayla çalıştır: `03_1`–`03_4` stored procedure dosyaları, `12_1` resim yolu yordamı, `14_1` stok grafiği yordamı, `07_1` günlük tabloları ve trigger'lar, ardından `16_Seed_Inventory.sql`. Son olarak `00_Check_Inventory.sql` ile raf/stok tablolarını kontrol et.
4. Uygulamayı başlat:

   ```powershell
   dotnet run --launch-profile https
   ```

5. Uygulamayı `https://localhost:7472` adresinde aç. Yönetici, kullanıcı ve sayfa izinleri için giriş yap; menüde stok kayıtları, raflar, EF ekranları, raporlar, grafikler, dosya yükleme ve log ekranları bulunur.

## Docker ile çalıştırma

`Projects/BlazorApp2472/.env` içinde `BLAZORAPP2472_CONNECTION_STRING` ve `BLAZORAPP2472B_CONNECTION_STRING` ayarları bulunmalıdır. İlk kurulumda `.env.example` dosyasını `.env` olarak kopyalayıp SQL Server parolasını gir. A veritabanı `BlazorApp2472`, B veritabanı `BlazorApp2472B` olmalıdır. B veritabanı yoksa önce `DbScripts/BlazorApp2472/15_1_Copy_Database.sql` betiğini SQL Server'da bir kez çalıştır. Ardından proje klasöründen:

```powershell
docker compose down --remove-orphans
docker compose up --build -d
```

Compose iki örneği başlatır: A `http://localhost:8072`, B `http://localhost:8073`. A/B farklı SQL veritabanlarını ve kalıcı dosya klasörlerini kullanır (`Files/BlazorApp2472A`, `Files/BlazorApp2472B`). Durdurmak için:

```powershell
docker compose down
```

## Öğretmene kısa demo sırası

1. Giriş yapıp menüdeki yetkili ekranları göster.
2. Bir raf ve stok kaydı ekle; standart CRUD ve EF ekranlarında listeleme, filtreleme, sıralama ve sayfalamayı göster.
3. Modal formunu, API üzerinden eklemeyi, resim/dosya yüklemeyi ve rapor dışa aktarmayı göster.
4. RESX ve JSON dil seçeneklerini; kullanıcı/rol ve menü yetki yönetimini aç.
5. Log ekranlarından dosya, veritabanı ve trigger kayıtlarını; iki grafik sayfasından Chart.js ve ScottPlot çıktısını göster.
6. A/B Docker örneklerini `8072` ve `8073` portlarında; ayrı DB ve `Files` alanlarıyla açıkla.

## Trigger günlüğü boşsa

Trigger günlüğü yalnızca `Warehouse.StockItem` (stok kaydı) veya `Warehouse.Shelf` (raf) satırı eklendiğinde, değiştirildiğinde ya da silindiğinde kayıt oluşturur. Listeleme yapmak kayıt üretmez. Önce `DbScripts/BlazorApp2472/07_1_Create_Table_Logs_Logs_Trigger.sql` dosyasını `BlazorApp2472` veritabanında çalıştır; sonra uygulamada bir stok kaydını veya rafı ekle/düzenle. `/logs_trigger` sayfası varsayılan olarak son 7 günü gösterir; gerekirse **Listele**'ye bas.

Özellik dosyalarının rubrik eşlemesi için [Doc-A Feature Map](Doc-A%20Feature%20Map.md), veritabanı işlemleri için [Doc-B Database Operations](Doc-B%20Database%20Operations.md) dosyasına bak.
