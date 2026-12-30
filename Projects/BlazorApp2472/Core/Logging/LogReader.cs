using DbContexts;
using Microsoft.EntityFrameworkCore;

namespace Logging;

public sealed class LogReader(FileLogger fileLogger, IDbContextFactory<XDbContext> contextFactory)
{
    public async Task<List<LogEntry>> ReadFileAsync(DateTime from, DateTime to)
    {
        var range = LogDates.UtcRange(from, to);
        var storedItems = await fileLogger.ReadAsync(range.From, range.To);
        return storedItems.Select(item => new LogEntry
        {
            Timestamp = LogDates.ToLocal(item.Timestamp),
            Level = item.Level,
            Category = DisplayCategory(item.Category, item.Message),
            Operation = item.Operation,
            Message = DisplayMessage(item.Message)
        }).ToList();
    }

    public async Task<List<LogEntryDb>> ReadDbAsync(DateTime from, DateTime to)
    {
        var range = LogDates.UtcRange(from, to);
        await using var db = await contextFactory.CreateDbContextAsync();
        var storedItems = await db.Logs.AsNoTracking()
            .Where(item => item.Timestamp >= range.From && item.Timestamp < range.To)
            .OrderByDescending(item => item.Timestamp).ThenByDescending(item => item.Id).ToListAsync();
        return storedItems.Select(item => new LogEntryDb
        {
            Id = item.Id,
            Timestamp = LogDates.ToLocal(item.Timestamp),
            Level = item.Level,
            Category = DisplayCategory(item.Category, item.Message),
            Operation = item.Operation,
            Message = DisplayMessage(item.Message)
        }).ToList();
    }

    public async Task<List<LogEntryTrigger>> ReadTriggerAsync(DateTime from, DateTime to)
    {
        var range = LogDates.UtcRange(from, to);
        await using var db = await contextFactory.CreateDbContextAsync();
        var items = await db.LogsTrigger.AsNoTracking()
            .Where(item => item.Timestamp >= range.From && item.Timestamp < range.To)
            .OrderByDescending(item => item.Timestamp).ThenByDescending(item => item.Id).ToListAsync();
        foreach (var item in items)
        {
            item.Timestamp = LogDates.ToLocal(item.Timestamp);
            item.TableName = DisplayTableName(item.TableName);
            item.OldValue = DisplayMessage(item.OldValue);
            item.NewValue = DisplayMessage(item.NewValue);
        }
        return items;
    }

    private static string DisplayCategory(string category, string message)
    {
        if (category.Equals("EFTable", StringComparison.OrdinalIgnoreCase))
        {
            if (message.StartsWith("StockItem ", StringComparison.OrdinalIgnoreCase)
                || message.StartsWith("Student ", StringComparison.OrdinalIgnoreCase)) return "EF_StokKayitlari";
            if (message.StartsWith("Shelf ", StringComparison.OrdinalIgnoreCase)
                || message.StartsWith("Department ", StringComparison.OrdinalIgnoreCase)) return "EF_Raflar";
            return "EF";
        }

        if (category.Equals("EF_Student", StringComparison.OrdinalIgnoreCase)) return "EF_StokKayitlari";
        if (category.Equals("EF_Students", StringComparison.OrdinalIgnoreCase)) return "EF_StokKayitlari";
        if (category.StartsWith("EF_Student_", StringComparison.OrdinalIgnoreCase))
            return StockCategory(category["EF_Student_".Length..], isEf: true);
        if (category.StartsWith("EF_Students_", StringComparison.OrdinalIgnoreCase))
            return StockCategory(category["EF_Students_".Length..], isEf: true);
        if (category.Equals("EF_StockItems", StringComparison.OrdinalIgnoreCase)) return "EF_StokKayitlari";
        if (category.StartsWith("EF_StockItems_", StringComparison.OrdinalIgnoreCase))
            return StockCategory(category["EF_StockItems_".Length..], isEf: true);
        if (category.Equals("EF_Department", StringComparison.OrdinalIgnoreCase)) return "EF_Raflar";
        if (category.Equals("EF_Departments", StringComparison.OrdinalIgnoreCase)) return "EF_Raflar";
        if (category.StartsWith("EF_Department_", StringComparison.OrdinalIgnoreCase))
            return ShelfCategory(category["EF_Department_".Length..], isEf: true);
        if (category.StartsWith("EF_Departments_", StringComparison.OrdinalIgnoreCase))
            return ShelfCategory(category["EF_Departments_".Length..], isEf: true);
        if (category.Equals("EF_Shelves", StringComparison.OrdinalIgnoreCase)) return "EF_Raflar";
        if (category.StartsWith("EF_Shelves_", StringComparison.OrdinalIgnoreCase))
            return ShelfCategory(category["EF_Shelves_".Length..], isEf: true);

        if (category.Equals("Student", StringComparison.OrdinalIgnoreCase)) return "StokKayitlari";
        if (category.Equals("Students", StringComparison.OrdinalIgnoreCase)) return "StokKayitlari";
        if (category.StartsWith("Student_", StringComparison.OrdinalIgnoreCase))
            return StockCategory(category["Student_".Length..]);
        if (category.StartsWith("Students_", StringComparison.OrdinalIgnoreCase))
            return StockCategory(category["Students_".Length..]);
        if (category.Equals("StockItems", StringComparison.OrdinalIgnoreCase)) return "StokKayitlari";
        if (category.StartsWith("StockItems_", StringComparison.OrdinalIgnoreCase))
            return StockCategory(category["StockItems_".Length..]);
        if (category.Equals("Department", StringComparison.OrdinalIgnoreCase)) return "Raflar";
        if (category.Equals("Departments", StringComparison.OrdinalIgnoreCase)) return "Raflar";
        if (category.StartsWith("Department_", StringComparison.OrdinalIgnoreCase))
            return ShelfCategory(category["Department_".Length..]);
        if (category.StartsWith("Departments_", StringComparison.OrdinalIgnoreCase))
            return ShelfCategory(category["Departments_".Length..]);
        if (category.Equals("Shelves", StringComparison.OrdinalIgnoreCase)) return "Raflar";
        if (category.StartsWith("Shelves_", StringComparison.OrdinalIgnoreCase))
            return ShelfCategory(category["Shelves_".Length..]);
        return category;
    }

    private static string StockCategory(string suffix, bool isEf = false)
    {
        var detail = suffix.Trim('_').ToLowerInvariant() switch
        {
            "simple" => "",
            "logs" => "_Loglar",
            "api" => "_API",
            "image" or "imageupload" => "_Resim",
            "modals" => "_Modals",
            "" => "",
            _ => "_" + suffix.Trim('_')
        };
        return (isEf ? "EF_" : "") + "StokKayitlari" + detail;
    }

    private static string ShelfCategory(string suffix, bool isEf = false)
    {
        var detail = suffix.Trim('_').ToLowerInvariant() switch
        {
            "simple" => "",
            "logs" => "_Loglar",
            "api" => "_API",
            "image" or "imageupload" => "_Resim",
            "modals" => "_Modals",
            "" => "",
            _ => "_" + suffix.Trim('_')
        };
        return (isEf ? "EF_" : "") + "Raflar" + detail;
    }

    private static string DisplayTableName(string tableName) => tableName switch
    {
        "Warehouse.StockItem" => "StokKayitlari",
        "Warehouse.Shelf" => "Raflar",
        "School.Student" => "StokKayitlari",
        "School.Department" => "Raflar",
        _ => tableName
    };

    private static string DisplayMessage(string? message) => (message ?? "")
        .Replace("Students", "Stok kayıtları", StringComparison.OrdinalIgnoreCase)
        .Replace("Student", "Stok kaydı", StringComparison.OrdinalIgnoreCase)
        .Replace("Departments", "Raflar", StringComparison.OrdinalIgnoreCase)
        .Replace("DepartmentId", "ShelfId", StringComparison.OrdinalIgnoreCase)
        .Replace("Department", "Raf", StringComparison.OrdinalIgnoreCase)
        .Replace("FirstName", "Name", StringComparison.OrdinalIgnoreCase)
        .Replace("LastName", "Sku", StringComparison.OrdinalIgnoreCase)
        .Replace("Gender", "CountStatus", StringComparison.OrdinalIgnoreCase)
        .Replace("StockItems", "Stok kayıtları", StringComparison.OrdinalIgnoreCase)
        .Replace("Stock item", "Stok kaydı", StringComparison.OrdinalIgnoreCase)
        .Replace("StockItem", "Stok kaydı", StringComparison.OrdinalIgnoreCase)
        .Replace("Shelves", "Raflar", StringComparison.OrdinalIgnoreCase)
        .Replace("Shelf", "Raf", StringComparison.OrdinalIgnoreCase);
}
