/*
   BlazorApp2472: restore a previously verified full backup.

   This replaces the current BlazorApp2472 database. The script stops with an
   error until both @BackupFile is set and @ConfirmReplace is changed to 1.
   Run it from a fresh query window connected to master, after stopping the app.
*/
USE [master];
GO
SET NOCOUNT ON;

DECLARE @DatabaseName sysname = N'BlazorApp2472';
DECLARE @BackupFile nvarchar(4000) = N'REPLACE_WITH_BACKUP_PATH_FROM_16_2';
DECLARE @ConfirmReplace bit = 0;

IF @@TRANCOUNT <> 0 OR (2 & @@OPTIONS) = 2
    THROW 51201, N'Açık/örtük transaction olmadan, yeni bir sorgu oturumunda çalıştırın.', 1;

IF ISNULL(IS_SRVROLEMEMBER(N'sysadmin'), 0) <> 1
    THROW 51202, N'Geri yükleme sysadmin yetkili bir bağlantı gerektirir.', 1;

IF @ConfirmReplace <> 1
    THROW 51203, N'Güvenlik kilidi açık. Yedek yolunu doğrulayıp @ConfirmReplace değerini 1 yapmadan veritabanı değiştirilmez.', 1;

IF @BackupFile = N'REPLACE_WITH_BACKUP_PATH_FROM_16_2'
    THROW 51204, N'@BackupFile değerine 16_2 betiğinin yazdırdığı sunucu yolunu girin.', 1;

IF DB_ID(@DatabaseName) IS NULL OR DB_ID(@DatabaseName) <= 4
    THROW 51205, N'Geri yüklenecek BlazorApp2472 veritabanı bulunamadı.', 1;

-- Geri yüklemeden önce dosyanın okunabilirliğini ve checksum değerlerini kontrol et.
RESTORE VERIFYONLY FROM DISK = @BackupFile WITH CHECKSUM;

ALTER DATABASE [BlazorApp2472] SET SINGLE_USER WITH ROLLBACK IMMEDIATE;

BEGIN TRY
    RESTORE DATABASE [BlazorApp2472]
        FROM DISK = @BackupFile
        WITH REPLACE, RECOVERY, CHECKSUM, STATS = 10;

    ALTER DATABASE [BlazorApp2472] SET MULTI_USER;
END TRY
BEGIN CATCH
    IF DB_ID(@DatabaseName) IS NOT NULL
        ALTER DATABASE [BlazorApp2472] SET MULTI_USER;
    THROW;
END CATCH;

SELECT name AS DatabaseName, state_desc AS DatabaseState
FROM sys.databases
WHERE name = @DatabaseName;
GO
