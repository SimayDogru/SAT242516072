USE [BlazorApp2472];
GO
SET NOCOUNT ON;

-- Uygulamanın kullandığı veritabanını ve raf/stok kayıtlarını kontrol eder.
-- Warehouse.Shelf = depo rafı; Warehouse.StockItem = stok kalemi.
-- Name = ürün adı; Sku = stok kodu; CountStatus = sayım durumu;
-- Quantity, CountedQuantity and MinimumQuantity destekli sayım ve kritik stok takibini sağlar.

SELECT
    @@SERVERNAME AS ServerName,
    DB_NAME() AS DatabaseName;

IF OBJECT_ID(N'Warehouse.Shelf', N'U') IS NULL
    THROW 50001, N'Depo rafı tablosu Warehouse.Shelf bulunamadı.', 1;

IF OBJECT_ID(N'Warehouse.StockItem', N'U') IS NULL
    THROW 50002, N'Stok kalemi tablosu Warehouse.StockItem bulunamadı.', 1;

SELECT N'Depo rafı' AS RecordType, COUNT_BIG(*) AS RecordCount
FROM Warehouse.Shelf
UNION ALL
SELECT N'Stok kalemi', COUNT_BIG(*)
FROM Warehouse.StockItem;

SELECT
    stock.Id AS StockItemId,
    stock.Name AS ProductName,
    stock.Sku AS StockCode,
    stock.Quantity,
    stock.CountedQuantity,
    stock.MinimumQuantity,
    CASE stock.CountStatus
        WHEN 0 THEN N'Sayım bekliyor'
        WHEN 1 THEN N'Sayım tamam'
        WHEN 2 THEN N'Fark var'
        ELSE N'Bilinmiyor'
    END AS CountStatus,
    CASE WHEN stock.Quantity <= stock.MinimumQuantity THEN CONVERT(bit, 1) ELSE CONVERT(bit, 0) END AS IsLowStock,
    stock.ShelfId AS ShelfId,
    shelf.Name AS ShelfName
FROM Warehouse.StockItem AS stock
LEFT JOIN Warehouse.Shelf AS shelf ON shelf.Id = stock.ShelfId
ORDER BY stock.Id;
