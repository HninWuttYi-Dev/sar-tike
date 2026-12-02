using Microsoft.EntityFrameworkCore;
using SarTike.Database.Entities;

namespace SarTike.Database;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<TblPerson> People => Set<TblPerson>();
    public DbSet<TblLetter> Letters => Set<TblLetter>();
    public DbSet<TblAuditLog> AuditLogs => Set<TblAuditLog>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<TblPerson>(entity =>
        {
            entity.ToTable("TblPerson");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Id).HasMaxLength(12);
            entity.Property(x => x.Name).IsRequired().HasMaxLength(200);
            entity.Property(x => x.MobileNo).HasMaxLength(50);
        });

        modelBuilder.Entity<TblLetter>(entity =>
        {
            entity.ToTable("TblLetter");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Id).HasMaxLength(12);
            entity.Property(x => x.SenderId).IsRequired().HasMaxLength(12);
            entity.Property(x => x.ReceiverId).IsRequired().HasMaxLength(12);
            entity.Property(x => x.Title).IsRequired().HasMaxLength(300);
            entity.Property(x => x.Body).IsRequired();
            entity.Property(x => x.Status).HasConversion<string>().HasMaxLength(40);
            entity.HasIndex(x => x.ReceiverId);
            entity.HasIndex(x => x.CreatedAt);
        });

        modelBuilder.Entity<TblAuditLog>(entity =>
        {
            entity.ToTable("TblAuditLog");
            // Use Sequence (INTEGER PRIMARY KEY) so SQLite auto-generates a monotonic sequence on insert;
            // keep Id as a unique 12-char business identifier.
            entity.HasKey(x => x.Sequence);
            entity.Property(x => x.Sequence).ValueGeneratedOnAdd();
            entity.HasIndex(x => x.Id).IsUnique();
            entity.Property(x => x.Id).IsRequired().HasMaxLength(12);
            entity.Property(x => x.Action).HasConversion<string>().HasMaxLength(30);
            entity.Property(x => x.ResourceType).IsRequired().HasMaxLength(50);
            entity.Property(x => x.TargetId).HasMaxLength(64);
            entity.Property(x => x.TargetLookupKey).HasMaxLength(64);
            entity.Property(x => x.ActorId).HasMaxLength(64);
            entity.Property(x => x.ActorRole).IsRequired().HasMaxLength(30);
            entity.Property(x => x.TargetPersonId).HasMaxLength(12);
            entity.Property(x => x.TargetPersonName).HasMaxLength(200);
            entity.Property(x => x.LetterTitle).HasMaxLength(300);
            entity.Property(x => x.Message).IsRequired();
            entity.HasIndex(x => x.TargetId);
            entity.HasIndex(x => x.TargetPersonId);
            entity.HasIndex(x => x.TargetLookupKey);
            entity.HasIndex(x => x.ActionDateTime);
        });
    }
}
