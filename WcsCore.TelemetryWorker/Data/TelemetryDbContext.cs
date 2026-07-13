using Microsoft.EntityFrameworkCore;

namespace WcsCore.TelemetryWorker.Data;

public class TelemetryDbContext : DbContext
{
    public TelemetryDbContext(DbContextOptions<TelemetryDbContext> options) : base(options) { }

    public DbSet<TelemetryRecord> TelemetryLogs { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<TelemetryRecord>().HasIndex(x => x.Barcode);
        modelBuilder.Entity<TelemetryRecord>().HasIndex(x => x.Timestamp);
    }
}