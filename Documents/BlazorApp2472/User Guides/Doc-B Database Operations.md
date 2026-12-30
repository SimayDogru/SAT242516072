# Doc-B — Database Operations

Bu adımlar `BlazorApp2472` SQL Server veritabanı içindir. SQL betiklerini veritabanına bağlanan bir SQL istemcisinde, yeni bir sorgu penceresinde ve açık transaction olmadan çalıştır. Betiklerdeki `BlazorApp2472` adını değiştirme.

## 1. Shrink

`DbScripts/BlazorApp2472/16_1_Shrink_Database.sql` önce mantıksal dosya adlarını ve mevcut boyutları gösterir. `@ConfirmShrink = 0` iken hiçbir küçültme yapmaz. Gerçek küçültmeden önce tam yedek al ve doğrula; ardından hedef boyutu değerlendirip `@ConfirmShrink` değerini bilinçli olarak `1` yap.

Küçültme, dosya boyutunu geri kazanmak için istisnai bakım adımıdır. Sık çalıştırmak indeks parçalanmasına ve sonraki büyüme işlemlerine yol açabilir.

## 2. Backup

1. `DbScripts/BlazorApp2472/16_2_Backup_Database.sql` dosyasını çalıştır.
2. Betik `BlazorApp2472_full_YYYYMMDD_HHMMSS.bak` adlı bir tam `COPY_ONLY` yedeği oluşturur ve `RESTORE VERIFYONLY WITH CHECKSUM` ile doğrular.
3. Sonuç tablosundaki `BackupFile` değerini not et. Yedek, SQL Server servisinin erişebildiği sunucu klasöründe oluşur; sorguyu açtığın bilgisayarın dosya yolu olmak zorunda değildir.
4. Yedeği SQL Server makinesinden ayrıca güvenli bir arşiv konumuna kopyala. SQL Server'ın varsayılan yedek klasörü yoksa betikteki `@BackupDirectory` değerini SQL Server üzerinde var olan ve servis hesabının yazabildiği klasöre ayarla.

## 3. Restore

Geri yükleme, mevcut `BlazorApp2472` veritabanının yerine yedeği koyar. Önce uygulamayı durdur ve geri yüklenecek yedeğin yolunu/kimliğini kontrol et.

1. `DbScripts/BlazorApp2472/16_3_Restore_Database.sql` dosyasındaki `@BackupFile` değerini backup adımında kaydettiğin SQL Server yoluyla değiştir.
2. Dosya başlığını ve checksum değerlerini kontrol etmek için `RESTORE VERIFYONLY` çalıştırılır.
3. Doğru yedeği seçtiğini tekrar kontrol ettikten sonra `@ConfirmReplace = 1` yapıp betiği `master` veritabanına bağlı yeni sorgu oturumunda çalıştır.
4. Sonuçta veritabanı `ONLINE` olmalı. Ardından uygulamayı yeniden başlat.

`@ConfirmReplace` varsayılan olarak `0` olduğundan, yanlışlıkla çalıştırma mevcut veritabanını değiştirmez. Geri yüklemeden önce ayrıca güncel bir yedek almak önerilir.
