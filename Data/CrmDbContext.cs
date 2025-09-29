using Microsoft.EntityFrameworkCore;
using CrmDemo.Data;

namespace CrmDemo.Data;

public class CrmDbContext : DbContext
{
    public CrmDbContext(DbContextOptions<CrmDbContext> options) : base(options) { }

    public DbSet<AppUser> Users => Set<AppUser>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AppUser>(e =>
        {
            e.HasIndex(u => u.Username).IsUnique();
            e.HasIndex(u => u.Email).IsUnique();
            e.Property(u => u.Username).HasMaxLength(64).IsRequired();
            e.Property(u => u.Email).HasMaxLength(256);
            e.Property(u => u.Name).HasMaxLength(100);
            e.Property(u => u.Surname).HasMaxLength(100);
            e.Property(u => u.Gender).HasMaxLength(32);
            e.Property(u => u.City).HasMaxLength(100);
            e.Property(u => u.Country).HasMaxLength(100);
        });
    }
}

