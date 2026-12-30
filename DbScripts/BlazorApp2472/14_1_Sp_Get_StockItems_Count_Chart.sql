USE BlazorApp2472
GO

CREATE OR ALTER PROCEDURE Warehouse.Sp_Get_StockItems_Count_Chart
    @Pagination nvarchar(max), @Where nvarchar(max)
AS
BEGIN
    SET NOCOUNT ON;
    -- Varsayılan: kategori=raf, seri=sayım durumu. SeriesBy=Shelf ile eksenler yer değiştirir.
    DECLARE @SeriesBy nvarchar(20) = COALESCE(JSON_VALUE(@Where, '$.SeriesBy'), N'CountStatus');

    ;WITH shelves AS
    (
        SELECT Id,
            CASE WHEN COUNT(*) OVER(PARTITION BY Name) > 1
                THEN CONCAT(COALESCE(Name, N'Raf'), N' (', Id, N')')
                ELSE COALESCE(NULLIF(Name, N''), CONCAT(N'Raf ', Id)) END AS Category
        FROM Warehouse.Shelf
    ), statuses AS
    (
        SELECT * FROM (VALUES
            (0, N'Sayım bekliyor'),
            (1, N'Sayım tamam'),
            (2, N'Fark var')) value(CountStatus, Name)
    ), counts AS
    (
        SELECT d.Id, d.Category, g.CountStatus, g.Name,
            CONVERT(float, COALESCE(SUM(s.Quantity), 0)) AS Value
        FROM shelves d
        CROSS JOIN statuses g
        LEFT JOIN Warehouse.StockItem s ON s.ShelfId = d.Id AND s.CountStatus = g.CountStatus
        GROUP BY d.Id, d.Category, g.CountStatus, g.Name
    )
    SELECT
        CASE WHEN @SeriesBy = N'Shelf' THEN Category ELSE Name END AS SeriesName,
        CASE WHEN @SeriesBy = N'Shelf' THEN Name ELSE Category END AS Category,
        Value,
        COUNT(*) OVER() AS TotalRecordCount,
        1 AS TotalPageCount
    FROM counts
    ORDER BY
        CASE WHEN @SeriesBy = N'Shelf' THEN Id ELSE CountStatus END,
        CASE WHEN @SeriesBy = N'Shelf' THEN CountStatus ELSE Id END;
END;
GO
