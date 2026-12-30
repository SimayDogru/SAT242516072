using Entities;
 
using Microsoft.EntityFrameworkCore;
using Logging;
namespace DbContexts;

public class XDbContext(DbContextOptions<XDbContext> options) : DbContext(options)
 
{

    // Tablolar
 
    public DbSet<Shelf> Shelves { get; set; }

    public DbSet<StockItem> StockItems { get; set; }

    public DbSet<LogEntryDb> Logs { get; set; }
    public DbSet<LogEntryTrigger> LogsTrigger { get; set; }

    // Yapılandırma
 
    protected override void OnModelCreating(ModelBuilder modelBuilder)
 
    {
 
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Shelf>().ToTable("Shelf", "Warehouse");
        modelBuilder.Entity<StockItem>().ToTable("StockItem", "Warehouse",
        table => table.UseSqlOutputClause(false));

        // Konum: OnModelCreating metodundaki tablo eşlemeleri.
        modelBuilder.Entity<LogEntryDb>().ToTable("Logs", "dbo", table => table.ExcludeFromMigrations());
        modelBuilder.Entity<LogEntryDb>().Property(log => log.Level).HasMaxLength(20);
        modelBuilder.Entity<LogEntryDb>().Property(log => log.Category).HasMaxLength(100);
        modelBuilder.Entity<LogEntryDb>().Property(log => log.Operation).HasMaxLength(20);
        modelBuilder.Entity<LogEntryTrigger>().ToTable("Logs_Trigger", "dbo", table => table.ExcludeFromMigrations());
        modelBuilder.Entity<LogEntryTrigger>().Property(log => log.Operation).IsUnicode(false);


        modelBuilder.Entity<Shelf>(entity =>
 
        {
 
            entity.Property(e => e.Name).HasMaxLength(100);
 
            entity.Property(e => e.CreatedBy).HasMaxLength(256);

        });

        modelBuilder.Entity<StockItem>(entity =>
 
        {
 
            entity.Property(e => e.Name).HasMaxLength(100);
 
            entity.Property(e => e.Sku).HasMaxLength(50);
 
            entity.Property(e => e.CreatedBy).HasMaxLength(256);

            entity.Property(e => e.CountStatus).HasDefaultValue((byte)0);

            entity.Property(e => e.Quantity).HasDefaultValue(0);
            entity.Property(e => e.MinimumQuantity).HasDefaultValue(0);

            entity.Property(e => e.ImagePath).HasMaxLength(1024);

            entity.HasIndex(e => new { e.Name, e.Sku })
                .HasDatabaseName("IX_StockItem_NameSku");

            entity.HasOne(e => e.Shelf)
 
                  .WithMany(d => d.StockItems)
 
                  .HasForeignKey(e => e.ShelfId)
 
                  .OnDelete(DeleteBehavior.Cascade)
                  .HasConstraintName("FK_StockItem_Shelf");
 
        });
 
    }
 
}
