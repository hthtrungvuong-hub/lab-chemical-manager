using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using LabChemicalManager.Models;

namespace LabChemicalManager.Data;

/// <summary>
/// Database Context
/// </summary>
public class ApplicationDbContext : IdentityDbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Chemical> Chemicals { get; set; }
    public DbSet<StockTransaction> StockTransactions { get; set; }
    public DbSet<Attachment> Attachments { get; set; }
    public DbSet<AuditLog> AuditLogs { get; set; }
    public DbSet<Setting> Settings { get; set; }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // Cấu hình Chemical
        builder.Entity<Chemical>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.ChemicalCode).IsRequired().HasMaxLength(50);
            entity.Property(e => e.ChemicalName).IsRequired().HasMaxLength(200);
            entity.Property(e => e.Unit).HasMaxLength(20);
            entity.Property(e => e.CurrentStock).HasPrecision(18, 2);
            entity.Property(e => e.MinimumStock).HasPrecision(18, 2);
            entity.HasIndex(e => e.ChemicalCode).IsUnique();
        });

        // Cấu hình StockTransaction
        builder.Entity<StockTransaction>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Quantity).HasPrecision(18, 2);
            entity.Property(e => e.TransactionType).IsRequired().HasMaxLength(20);
            entity.HasOne(e => e.Chemical)
                .WithMany(c => c.StockTransactions)
                .HasForeignKey(e => e.ChemicalId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // Cấu hình Attachment
        builder.Entity<Attachment>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.FileName).IsRequired().HasMaxLength(255);
            entity.Property(e => e.FileType).HasMaxLength(20);
            entity.HasOne(e => e.Chemical)
                .WithMany(c => c.Attachments)
                .HasForeignKey(e => e.ChemicalId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // Cấu hình AuditLog
        builder.Entity<AuditLog>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.ActionType).IsRequired().HasMaxLength(50);
            entity.Property(e => e.EntityName).HasMaxLength(100);
            entity.HasIndex(e => e.Timestamp);
        });

        // Cấu hình Setting
        builder.Entity<Setting>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Key).IsRequired().HasMaxLength(100);
            entity.HasIndex(e => e.Key).IsUnique();
        });
    }
}