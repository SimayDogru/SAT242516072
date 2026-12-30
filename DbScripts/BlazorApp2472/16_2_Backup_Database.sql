/*
   BlazorApp2472: full copy-only database backup with checksum verification.
   The SQL Server service writes the .bak file to its own backup directory.
*/
USE [master];
GO
SET NOCOUNT ON;

DECLARE @DatabaseName sysname = N'BlazorApp2472';
DECLARE @BackupDirectory nvarchar(4000) = NULL;

IF @@TRANCOUNT <> 0 OR (2 & @@OPTIONS) = 2
    THROW 51101, N'Açık/örtük transaction olmadan, yeni bir sorgu oturumunda çalıştırın.', 1;

IF ISNULL(IS_SRVROLEMEMBER(N'sysadmin'), 0) <> 1
    THROW 51102, N'Yedekleme sysadmin yetkili bir bağlantı gerektirir.', 1;

IF DB_ID(@DatabaseName) IS NULL OR DB_ID(@DatabaseName) <= 4
    THROW 51103, N'BlazorApp2472 kullanıcı veritabanı bulunamadı.', 1;

IF NOT EXISTS (SELECT 1 FROM sys.databases WHERE name = @DatabaseName AND state = 0)
    THROW 51104, N'BlazorApp2472 veritabanı çevrimiçi olmalıdır.', 1;

IF @BackupDirectory IS NULL
    SET @BackupDirectory = CONVERT(nvarchar(4000), SERVERPROPERTY(N'InstanceDefaultBackupPath'));

IF NULLIF(LTRIM(RTRIM(@BackupDirectory)), N'') IS NULL
    THROW 51105, N'SQL Server varsayılan yedek klasörünü vermedi; @BackupDirectory değerini SQL Server üzerindeki yazılabilir bir klasöre ayarlayın.', 1;

IF RIGHT(@BackupDirectory, 1) NOT IN (N'/', N'\')
    SET @BackupDirectory += CASE WHEN CHARINDEX(N'/', @BackupDirectory) > 0 THEN N'/' ELSE N'\' END;

DECLARE @BackupFile nvarchar(4000) =
    @BackupDirectory + @DatabaseName + N'_full_' +
    CONVERT(nvarchar(8), GETDATE(), 112) + N'_' +
    REPLACE(CONVERT(nvarchar(8), GETDATE(), 108), N':', N'') + N'.bak';

DECLARE @Command nvarchar(max) =
    N'BACKUP DATABASE ' + QUOTENAME(@DatabaseName) +
    N' TO DISK = N''' + REPLACE(@BackupFile, N'''', N'''''') +
    N''' WITH COPY_ONLY, CHECKSUM, COMPRESSION, STATS = 10;' + CHAR(10) +
    N'RESTORE VERIFYONLY FROM DISK = N''' + REPLACE(@BackupFile, N'''', N'''''') +
    N''' WITH CHECKSUM;';

EXEC sys.sp_executesql @Command;

SELECT @DatabaseName AS DatabaseName,
       @BackupFile AS BackupFile,
       N'RESTORE VERIFYONLY başarıyla tamamlandı.' AS Verification;
GO
