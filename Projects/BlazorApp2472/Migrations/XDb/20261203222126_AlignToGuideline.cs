using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BlazorApp2472.Migrations.XDb
{
    /// <inheritdoc />
    public partial class AlignToGuideline : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_StockItems_Shelves_ShelfId",
                table: "StockItems");

            migrationBuilder.DropPrimaryKey(
                name: "PK_StockItems",
                table: "StockItems");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Shelves",
                table: "Shelves");

            migrationBuilder.EnsureSchema(
                name: "Warehouse");

            migrationBuilder.RenameTable(
                name: "StockItems",
                newName: "StockItem",
                newSchema: "Warehouse");

            migrationBuilder.RenameTable(
                name: "Shelves",
                newName: "Shelf",
                newSchema: "Warehouse");

            migrationBuilder.RenameIndex(
                name: "IX_StockItems_ShelfId",
                schema: "Warehouse",
                table: "StockItem",
                newName: "IX_StockItem_ShelfId");

            migrationBuilder.AlterColumn<byte>(
                name: "CountStatus",
                schema: "Warehouse",
                table: "StockItem",
                type: "tinyint",
                nullable: false,
                defaultValue: (byte)0,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<string>(
                name: "Name",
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

            migrationBuilder.AddColumn<string>(
                name: "ImagePath",
                schema: "Warehouse",
                table: "StockItem",
                type: "nvarchar(1024)",
                maxLength: 1024,
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                schema: "Warehouse",
                table: "Shelf",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100,
                oldNullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_StockItem",
                schema: "Warehouse",
                table: "StockItem",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Shelf",
                schema: "Warehouse",
                table: "Shelf",
                column: "Id");

            migrationBuilder.CreateIndex(
                name: "IX_StockItem_NameSku",
                schema: "Warehouse",
                table: "StockItem",
                columns: new[] { "Name", "Sku" });

            migrationBuilder.AddForeignKey(
                name: "FK_StockItem_Shelf",
                schema: "Warehouse",
                table: "StockItem",
                column: "ShelfId",
                principalSchema: "Warehouse",
                principalTable: "Shelf",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_StockItem_Shelf",
                schema: "Warehouse",
                table: "StockItem");

            migrationBuilder.DropPrimaryKey(
                name: "PK_StockItem",
                schema: "Warehouse",
                table: "StockItem");

            migrationBuilder.DropIndex(
                name: "IX_StockItem_NameSku",
                schema: "Warehouse",
                table: "StockItem");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Shelf",
                schema: "Warehouse",
                table: "Shelf");

            migrationBuilder.DropColumn(
                name: "ImagePath",
                schema: "Warehouse",
                table: "StockItem");

            migrationBuilder.RenameTable(
                name: "StockItem",
                schema: "Warehouse",
                newName: "StockItems");

            migrationBuilder.RenameTable(
                name: "Shelf",
                schema: "Warehouse",
                newName: "Shelves");

            migrationBuilder.RenameIndex(
                name: "IX_StockItem_ShelfId",
                table: "StockItems",
                newName: "IX_StockItems_ShelfId");

            migrationBuilder.AlterColumn<int>(
                name: "CountStatus",
                table: "StockItems",
                type: "int",
                nullable: false,
                oldClrType: typeof(byte),
                oldType: "tinyint",
                oldDefaultValue: (byte)0);

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "StockItems",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50);

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "Shelves",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(100)",
                oldMaxLength: 100);

            migrationBuilder.AddPrimaryKey(
                name: "PK_StockItems",
                table: "StockItems",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Shelves",
                table: "Shelves",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_StockItems_Shelves_ShelfId",
                table: "StockItems",
                column: "ShelfId",
                principalTable: "Shelves",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
