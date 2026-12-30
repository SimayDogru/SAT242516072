USE BlazorApp2472

GO
 
-- Filtreleme, sıralama ve sayfalama yordamını oluştur veya değiştir

create or alter procedure Warehouse.Sp_Get_StockItems

    -- Sayfalama ve sıralama ölçütlerini JSON biçiminde al

    @Pagination nvarchar(max),

    -- Filtreleme ölçütlerini JSON biçiminde al

    @Where nvarchar(max)

as

begin

    -- Etkilenen satır sayısı iletilerini kapat

    set nocount on
 
    -- Sayfalama değişkenlerini hazırla

    declare @PageNumber int = try_convert(int, json_value(@Pagination, '$.PageNumber'))

    declare @PageSize int = try_convert(int, json_value(@Pagination, '$.PageSize'))
 
    -- Sıralama değişkenini hazırla

    declare @OrderBy nvarchar(100) = json_value(@Pagination, '$.OrderBy')
 
    -- Geçersiz sayfalama değerlerini düzelt

    if @PageNumber is null or @PageNumber < 1

        set @PageNumber = 1
 
    if @PageSize is null or @PageSize < 1

        set @PageSize = 10
 
    if @PageSize > 1000

        set @PageSize = 1000
 
    -- Filtreleme değişkenlerini hazırla

    declare @Id nvarchar(4000) = nullif(replace(trim(json_value(@Where, '$.Id')), ',', ';'), '')

    declare @Name nvarchar(4000) = nullif(replace(trim(json_value(@Where, '$.Name')), ',', ';'), '')

    declare @Sku nvarchar(4000) = nullif(replace(trim(json_value(@Where, '$.Sku')), ',', ';'), '')

    declare @Quantity int = try_convert(int, nullif(trim(json_value(@Where, '$.Quantity')), ''))

    declare @CountedQuantity int = try_convert(int, nullif(trim(json_value(@Where, '$.CountedQuantity')), ''))

    declare @MinimumQuantity int = try_convert(int, nullif(trim(json_value(@Where, '$.MinimumQuantity')), ''))

    declare @CountStatus nvarchar(4000) = nullif(replace(trim(json_value(@Where, '$.CountStatus')), ',', ';'), '')

    declare @ShelfId nvarchar(4000) = nullif(replace(trim(json_value(@Where, '$.ShelfId')), ',', ';'), '')
 
    -- Kimlik filtrelerini alt ve üst sınır aralıklarına ayrıştır

    declare @IdRanges table (MinId int not null, MaxId int not null)
 
    insert into @IdRanges (MinId, MaxId)

    select limits.MinId, limits.MaxId

    from string_split(@Id, ';') ss

    cross apply (values (charindex('-', ss.value))) dash(Position)

    cross apply (values

    (

        try_convert(int, nullif(trim(case when dash.Position = 0

            then ss.value else left(ss.value, nullif(dash.Position, 0) - 1) end), '')),

        try_convert(int, nullif(trim(case when dash.Position = 0

            then ss.value else substring(ss.value, dash.Position + 1, 4000) end), ''))

    )) limits(MinId, MaxId)

    where limits.MinId is not null and limits.MaxId is not null
 
    -- Filtreleme, sıralama ve sayfalama sorgusunu başlat

    ;with

    -- Temel kayıtları seç

    cte_base as

    (

        select Id, Name, Sku, Quantity, CountedQuantity, MinimumQuantity, CountStatus, ShelfId, ImagePath, CreatedBy, CreatedDateTime

        from Warehouse.StockItem

    )

    -- Kayıtları verilen ölçütlere göre filtrele

    ,cte_filter as

    (

        select *

        from cte_base b

        where (@Id is null or exists

              (select 1

               from @IdRanges r

               where b.Id between r.MinId and r.MaxId))

          and (@Name is null or exists

              (select 1

               from string_split(@Name, ';') ss

               where trim(ss.value) <> ''

                 and charindex(trim(ss.value), b.Name, 1) > 0))

          and (@Sku is null or exists

              (select 1

               from string_split(@Sku, ';') ss

               where trim(ss.value) <> ''

                 and charindex(trim(ss.value), b.Sku, 1) > 0))

          and (@Quantity is null or b.Quantity = @Quantity)

          and (@CountedQuantity is null or b.CountedQuantity = @CountedQuantity)

          and (@MinimumQuantity is null or b.MinimumQuantity = @MinimumQuantity)

          and (@CountStatus is null or exists

              (select 1

               from string_split(@CountStatus, ';') ss

               where try_convert(tinyint, trim(ss.value)) = b.CountStatus))

          and (@ShelfId is null or exists

              (select 1

               from string_split(@ShelfId, ';') ss

               where try_convert(int, trim(ss.value)) = b.ShelfId))

    )

    -- Kayıtları sırala ve satırları numaralandır

    ,cte_order as

    (

        select *, row_number() over (order by

            case when @OrderBy = 'Id ASC' then Id end asc,

            case when @OrderBy = 'Id DESC' then Id end desc,

            case when @OrderBy = 'Name ASC' then Name end asc,

            case when @OrderBy = 'Name DESC' then Name end desc,

            case when @OrderBy = 'Sku ASC' then Sku end asc,

            case when @OrderBy = 'Sku DESC' then Sku end desc,

            case when @OrderBy = 'Quantity ASC' then Quantity end asc,

            case when @OrderBy = 'Quantity DESC' then Quantity end desc,

            case when @OrderBy = 'CountedQuantity ASC' then CountedQuantity end asc,

            case when @OrderBy = 'CountedQuantity DESC' then CountedQuantity end desc,

            case when @OrderBy = 'MinimumQuantity ASC' then MinimumQuantity end asc,

            case when @OrderBy = 'MinimumQuantity DESC' then MinimumQuantity end desc,

            case when @OrderBy = 'CountStatus ASC' then CountStatus end asc,

            case when @OrderBy = 'CountStatus DESC' then CountStatus end desc,

            case when @OrderBy = 'ShelfId ASC' then ShelfId end asc,

            case when @OrderBy = 'ShelfId DESC' then ShelfId end desc,

            Id asc

        ) as RowNumber

        from cte_filter

    )

    -- Toplam sayfa sayısını ve geçerli sayfa numarasını hesapla

    ,cte_page_summary as

    (

        select case when @PageNumber > TotalPageCount and TotalPageCount > 0

                    then TotalPageCount else @PageNumber end as PageNumber,

               TotalRecordCount, TotalPageCount

        from

        (

            select TotalRecordCount,

                   convert(int, ceiling(TotalRecordCount * 1.0 / @PageSize)) as TotalPageCount

            from (select count(*) as TotalRecordCount from cte_filter) trc

        ) totals

    )

    -- İstenen sayfadaki kayıtları seç

    ,cte_pagination as

    (

        select o.*, p.PageNumber, p.TotalRecordCount, p.TotalPageCount

        from cte_order o

            cross join cte_page_summary p

        where o.RowNumber > (p.PageNumber - 1) * @PageSize

          and o.RowNumber <= p.PageNumber * @PageSize

    )

    -- Döndürülecek kayıt kümesini hazırla

    ,cte_finally as

    (

        select *, row_number() over (order by RowNumber) as PageRowNumber

        from cte_pagination

    )

    -- Sorgu sonuçlarını, sayfalama bilgileri ilk satırda olacak şekilde döndür

    select Id, Name, Sku, Quantity, CountedQuantity, MinimumQuantity, CountStatus, ShelfId, ImagePath, CreatedBy, CreatedDateTime, RowNumber

            , iif(PageRowNumber=1, PageNumber, null) PageNumber

            , iif(PageRowNumber=1, TotalRecordCount, null) TotalRecordCount

            , iif(PageRowNumber=1, TotalPageCount, null) TotalPageCount

    from cte_finally

    order by RowNumber

end

go

 
