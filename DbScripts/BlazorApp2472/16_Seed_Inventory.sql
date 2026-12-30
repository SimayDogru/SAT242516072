USE [BlazorApp2472];
GO
SET NOCOUNT ON;
SET XACT_ABORT ON;

-- Başlangıç raf ve stok örneklerini yalnızca eksik olanlar için ekler.
-- Mevcut rafları/stokları güncellemez veya silmez; tekrar çalıştırılabilir.
BEGIN TRY
    BEGIN TRANSACTION;

    IF OBJECT_ID(N'Warehouse.Shelf', N'U') IS NULL
        THROW 50001, N'Depo rafı tablosu Warehouse.Shelf bulunamadı.', 1;

    IF OBJECT_ID(N'Warehouse.StockItem', N'U') IS NULL
        THROW 50002, N'Stok kalemi tablosu Warehouse.StockItem bulunamadı.', 1;

    IF NOT EXISTS (SELECT 1 FROM Warehouse.Shelf WHERE Name = N'Raf-A01')
        INSERT INTO Warehouse.Shelf (Name, CreatedDateTime)
        VALUES (N'Raf-A01', GETDATE());

    IF NOT EXISTS (SELECT 1 FROM Warehouse.Shelf WHERE Name = N'Raf-C01')
        INSERT INTO Warehouse.Shelf (Name, CreatedDateTime)
        VALUES (N'Raf-C01', GETDATE());

    DECLARE @RafA01Id int = (
        SELECT TOP (1) Id FROM Warehouse.Shelf WHERE Name = N'Raf-A01' ORDER BY Id
    );
    DECLARE @RafC01Id int = (
        SELECT TOP (1) Id FROM Warehouse.Shelf WHERE Name = N'Raf-C01' ORDER BY Id
    );

    INSERT INTO Warehouse.StockItem (Name, Sku, Quantity, CountedQuantity, MinimumQuantity, CountStatus, ShelfId, CreatedDateTime)
    SELECT N'Matkap', N'STK-1001', 8, 8, 2, 1, @RafA01Id, GETDATE()
    WHERE NOT EXISTS (SELECT 1 FROM Warehouse.StockItem WHERE Sku = N'STK-1001');

    INSERT INTO Warehouse.StockItem (Name, Sku, Quantity, CountedQuantity, MinimumQuantity, CountStatus, ShelfId, CreatedDateTime)
    SELECT N'Pense', N'STK-1002', 12, 10, 3, 2, @RafC01Id, GETDATE()
    WHERE NOT EXISTS (SELECT 1 FROM Warehouse.StockItem WHERE Sku = N'STK-1002');

    INSERT INTO Warehouse.StockItem (Name, Sku, Quantity, CountedQuantity, MinimumQuantity, CountStatus, ShelfId, CreatedDateTime)
    SELECT N'Bağlantı kablosu', N'STK-1003', 4, NULL, 5, 0, @RafA01Id, GETDATE()
    WHERE NOT EXISTS (SELECT 1 FROM Warehouse.StockItem WHERE Sku = N'STK-1003');

    COMMIT TRANSACTION;
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
    THROW;
END CATCH;

SELECT N'Depo rafı' AS RecordType, COUNT_BIG(*) AS RecordCount
FROM Warehouse.Shelf
WHERE Name IN (N'Raf-A01', N'Raf-C01')
UNION ALL
SELECT N'Stok kalemi', COUNT_BIG(*)
FROM Warehouse.StockItem
WHERE Sku IN (N'STK-1001', N'STK-1002');
