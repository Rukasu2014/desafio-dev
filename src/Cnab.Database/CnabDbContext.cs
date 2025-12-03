using Microsoft.EntityFrameworkCore;
using Cnab.Database.Contracts.Entities;

namespace Cnab.Database;

public class CnabDbContext : DbContext
{
    public CnabDbContext(DbContextOptions<CnabDbContext> options) : base(options)
    {
    }

    public DbSet<Store> Stores { get; set; } = null!;
    public DbSet<Transaction> Transactions { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Store configuration
        modelBuilder.Entity<Store>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).HasMaxLength(19).IsRequired();
            entity.Property(e => e.OwnerName).HasMaxLength(14).IsRequired();
            entity.Property(e => e.Balance).HasPrecision(15, 2);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");

            entity.HasMany(e => e.Transactions)
                .WithOne(t => t.Store)
                .HasForeignKey(t => t.StoreId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // Transaction configuration
        modelBuilder.Entity<Transaction>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Type).IsRequired();
            entity.Property(e => e.Date).IsRequired();
            entity.Property(e => e.Amount).HasPrecision(15, 2).IsRequired();
            entity.Property(e => e.Cpf).HasMaxLength(11).IsRequired();
            entity.Property(e => e.Card).HasMaxLength(12).IsRequired();
            entity.Property(e => e.Time).IsRequired();
            entity.Property(e => e.TransactionTypeDescription).HasMaxLength(30).IsRequired();
            entity.Property(e => e.Sign).IsRequired();
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("CURRENT_TIMESTAMP");

            entity.HasOne(e => e.Store)
                .WithMany(s => s.Transactions)
                .HasForeignKey(e => e.StoreId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasIndex(e => e.StoreId);
            entity.HasIndex(e => e.Date);
        });
    }
}
