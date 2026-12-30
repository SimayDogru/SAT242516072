using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BlazorApp2472.Migrations.XDb;

public partial class AddStockCountFields : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("""
            -- Eski tetikleyiciler Student kolon adlarına bağlıdır ve şema dönüşümünden sonra çalışamaz.
            IF OBJECT_ID(N'School.TR_Student_Logs', N'TR') IS NOT NULL
                DROP TRIGGER [School].[TR_Student_Logs];
            IF OBJECT_ID(N'School.TR_Department_Logs', N'TR') IS NOT NULL
                DROP TRIGGER [School].[TR_Department_Logs];

            IF OBJECT_ID(N'Warehouse.StockItem', N'U') IS NULL
               AND OBJECT_ID(N'School.Student', N'U') IS NOT NULL
            BEGIN
                IF SCHEMA_ID(N'Warehouse') IS NULL EXEC(N'CREATE SCHEMA [Warehouse]');
                ALTER SCHEMA [Warehouse] TRANSFER [School].[Department];
                ALTER SCHEMA [Warehouse] TRANSFER [School].[Student];
                EXEC sp_rename N'Warehouse.Department', N'Shelf';
                EXEC sp_rename N'Warehouse.Student', N'StockItem';
                EXEC sp_rename N'Warehouse.StockItem.FirstName', N'Name', N'COLUMN';
                EXEC sp_rename N'Warehouse.StockItem.LastName', N'Sku', N'COLUMN';
                EXEC sp_rename N'Warehouse.StockItem.Gender', N'CountStatus', N'COLUMN';
                EXEC sp_rename N'Warehouse.StockItem.DepartmentId', N'ShelfId', N'COLUMN';
                EXEC sp_rename N'Warehouse.StockItem.IX_Student_FirstNameLastName', N'IX_StockItem_NameSku', N'INDEX';
                EXEC sp_rename N'Warehouse.StockItem.IX_Student_DepartmentId', N'IX_StockItem_ShelfId', N'INDEX';
                ALTER TABLE [Warehouse].[StockItem] DROP CONSTRAINT [FK_Student_Department];
                ALTER TABLE [Warehouse].[StockItem] ADD CONSTRAINT [FK_StockItem_Shelf]
                    FOREIGN KEY ([ShelfId]) REFERENCES [Warehouse].[Shelf] ([Id]) ON DELETE CASCADE;
            END

            IF OBJECT_ID(N'dbo.Logs_Trigger', N'U') IS NOT NULL
            BEGIN
                UPDATE dbo.Logs_Trigger
                SET TableName = CASE TableName
                    WHEN N'School.Student' THEN N'Warehouse.StockItem'
                    WHEN N'School.Department' THEN N'Warehouse.Shelf'
                    ELSE TableName END,
                    OldValue = REPLACE(REPLACE(REPLACE(REPLACE(OldValue,
                        N'"FirstName"', N'"Name"'), N'"LastName"', N'"Sku"'),
                        N'"Gender"', N'"CountStatus"'), N'"DepartmentId"', N'"ShelfId"'),
                    NewValue = REPLACE(REPLACE(REPLACE(REPLACE(NewValue,
                        N'"FirstName"', N'"Name"'), N'"LastName"', N'"Sku"'),
                        N'"Gender"', N'"CountStatus"'), N'"DepartmentId"', N'"ShelfId"')
                WHERE TableName IN (N'School.Student', N'School.Department');
            END

            IF OBJECT_ID(N'dbo.Logs', N'U') IS NOT NULL
            BEGIN
                UPDATE dbo.Logs
                SET Category = REPLACE(REPLACE(Category, N'Students', N'StockItems'), N'Departments', N'Shelves'),
                    Message = REPLACE(REPLACE(REPLACE(Message, N'Student', N'Stock item'), N'Department', N'Shelf'), N'School.', N'Warehouse.')
                WHERE Category LIKE N'%Students%' OR Category LIKE N'%Departments%'
                    OR Message LIKE N'%Student%' OR Message LIKE N'%Department%' OR Message LIKE N'%School.%';
            END
            """);

        migrationBuilder.Sql("""
            UPDATE [Warehouse].[StockItem]
            SET [Sku] = CONCAT(N'STK-', [Id])
            WHERE [Sku] IS NULL OR LTRIM(RTRIM([Sku])) = N'';
            """);

        migrationBuilder.AlterColumn<string>(
            name: "Name",
            schema: "Warehouse",
            table: "StockItem",
            type: "nvarchar(100)",
            maxLength: 100,
            nullable: false,
            defaultValue: "",
            oldClrType: typeof(string),
            oldType: "nvarchar(50)",
            oldMaxLength: 50);

        migrationBuilder.AlterColumn<string>(
            name: "Sku",
            schema: "Warehouse",
            table: "StockItem",
            type: "nvarchar(50)",
            maxLength: 50,
            nullable: false,
            defaultValue: "",
            oldClrType: typeof(string),
            oldType: "nvarchar(50)",
            oldMaxLength: 50,
            oldNullable: true);

        migrationBuilder.AddColumn<int>(
            name: "Quantity",
            schema: "Warehouse",
            table: "StockItem",
            type: "int",
            nullable: false,
            defaultValue: 0);

        migrationBuilder.AddColumn<int>(
            name: "CountedQuantity",
            schema: "Warehouse",
            table: "StockItem",
            type: "int",
            nullable: true);

        migrationBuilder.AddColumn<int>(
            name: "MinimumQuantity",
            schema: "Warehouse",
            table: "StockItem",
            type: "int",
            nullable: false,
            defaultValue: 0);

        migrationBuilder.Sql("""
            CREATE OR ALTER TRIGGER [Warehouse].[TR_StockItem_Logs]
            ON [Warehouse].[StockItem]
            AFTER INSERT, UPDATE, DELETE
            AS
            BEGIN
                SET NOCOUNT ON;

                INSERT INTO dbo.Logs_Trigger (TableName, Operation, OldValue, NewValue)
                SELECT N'Warehouse.StockItem',
                    CASE WHEN d.Id IS NULL THEN 'INSERT'
                         WHEN i.Id IS NULL THEN 'DELETE'
                         ELSE 'UPDATE' END,
                    CASE WHEN d.Id IS NOT NULL THEN
                        (SELECT d.Id, d.Name, d.Sku, d.Quantity, d.CountedQuantity, d.MinimumQuantity,
                                d.CountStatus, d.ShelfId, d.ImagePath, d.CreatedBy, d.CreatedDateTime
                         FOR JSON PATH, INCLUDE_NULL_VALUES, WITHOUT_ARRAY_WRAPPER) END,
                    CASE WHEN i.Id IS NOT NULL THEN
                        (SELECT i.Id, i.Name, i.Sku, i.Quantity, i.CountedQuantity, i.MinimumQuantity,
                                i.CountStatus, i.ShelfId, i.ImagePath, i.CreatedBy, i.CreatedDateTime
                         FOR JSON PATH, INCLUDE_NULL_VALUES, WITHOUT_ARRAY_WRAPPER) END
                FROM inserted i
                    FULL JOIN deleted d ON d.Id = i.Id;
            END;
            """);

        migrationBuilder.Sql("""
            CREATE OR ALTER TRIGGER [Warehouse].[TR_Shelf_Logs]
            ON [Warehouse].[Shelf]
            AFTER INSERT, UPDATE, DELETE
            AS
            BEGIN
                SET NOCOUNT ON;

                INSERT INTO dbo.Logs_Trigger (TableName, Operation, OldValue, NewValue)
                SELECT N'Warehouse.Shelf',
                    CASE WHEN d.Id IS NULL THEN 'INSERT'
                         WHEN i.Id IS NULL THEN 'DELETE'
                         ELSE 'UPDATE' END,
                    CASE WHEN d.Id IS NOT NULL THEN
                        (SELECT d.Id, d.Name, d.CreatedBy, d.CreatedDateTime
                         FOR JSON PATH, INCLUDE_NULL_VALUES, WITHOUT_ARRAY_WRAPPER) END,
                    CASE WHEN i.Id IS NOT NULL THEN
                        (SELECT i.Id, i.Name, i.CreatedBy, i.CreatedDateTime
                         FOR JSON PATH, INCLUDE_NULL_VALUES, WITHOUT_ARRAY_WRAPPER) END
                FROM inserted i
                    FULL JOIN deleted d ON d.Id = i.Id;
            END;
            """);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(name: "Quantity", schema: "Warehouse", table: "StockItem");
        migrationBuilder.DropColumn(name: "CountedQuantity", schema: "Warehouse", table: "StockItem");
        migrationBuilder.DropColumn(name: "MinimumQuantity", schema: "Warehouse", table: "StockItem");

        migrationBuilder.AlterColumn<string>(
            name: "Name",
            schema: "Warehouse",
            table: "StockItem",
            type: "nvarchar(50)",
            maxLength: 50,
            nullable: false,
            defaultValue: "",
            oldClrType: typeof(string),
            oldType: "nvarchar(100)",
            oldMaxLength: 100);

        migrationBuilder.AlterColumn<string>(
            name: "Sku",
            schema: "Warehouse",
            table: "StockItem",
            type: "nvarchar(50)",
            maxLength: 50,
            nullable: true,
            oldClrType: typeof(string),
            oldType: "nvarchar(50)",
            oldMaxLength: 50,
            oldNullable: false,
            oldDefaultValue: "");
    }
}
