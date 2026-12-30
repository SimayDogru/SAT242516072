/*
   BlazorApp2472: database shrink demonstration.

   Shrinking can fragment indexes and usually should not be a routine task.
   Make and verify a backup first. This script is preview-only until
   @ConfirmShrink is explicitly changed to 1.
*/
USE [BlazorApp2472];
GO
SET NOCOUNT ON;

DECLARE @ConfirmShrink bit = 0;
DECLARE @TargetSizeMB int = 1024;

IF @@TRANCOUNT <> 0 OR (2 & @@OPTIONS) = 2
    THROW 51001, N'Açık/örtük transaction olmadan, yeni bir sorgu oturumunda çalıştırın.', 1;

IF ISNULL(IS_SRVROLEMEMBER(N'sysadmin'), 0) <> 1
    THROW 51002, N'Bu bakım adımı sysadmin yetkili bir bağlantı gerektirir.', 1;

IF DB_ID(N'BlazorApp2472') IS NULL OR DATABASEPROPERTYEX(N'BlazorApp2472', N'Status') <> N'ONLINE'
    THROW 51003, N'BlazorApp2472 veritabanı çevrimiçi olmalıdır.', 1;

IF @TargetSizeMB < 128
    THROW 51004, N'Hedef boyut 128 MB veya daha büyük olmalıdır.', 1;

SELECT name AS LogicalFileName,
       type_desc AS FileType,
       CONVERT(decimal(12, 2), size / 128.0) AS CurrentSizeMB
FROM sys.database_files
ORDER BY file_id;

IF @ConfirmShrink = 0
BEGIN
    PRINT N'Önizleme tamamlandı; küçültme yapılmadı. Yedek doğrulandıktan sonra @ConfirmShrink değerini 1 yapın.';
    RETURN;
END;

DECLARE @DataFile sysname;
SELECT TOP (1) @DataFile = name
FROM sys.database_files
WHERE type_desc = N'ROWS'
ORDER BY file_id;

IF @DataFile IS NULL
    THROW 51005, N'Küçültülecek veri dosyası bulunamadı.', 1;

DECLARE @Command nvarchar(max) =
    N'DBCC SHRINKFILE (N''' + REPLACE(@DataFile, N'''', N'''''') +
    N''', ' + CONVERT(nvarchar(12), @TargetSizeMB) + N') WITH NO_INFOMSGS;';

PRINT @Command;
EXEC sys.sp_executesql @Command;

SELECT name AS LogicalFileName,
       type_desc AS FileType,
       CONVERT(decimal(12, 2), size / 128.0) AS CurrentSizeMB
FROM sys.database_files
ORDER BY file_id;
GO
