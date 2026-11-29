using Microsoft.EntityFrameworkCore;
using CostumeRental.Api.Models;

namespace CostumeRental.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
        
    }
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasSequence<int>("CostumeCodes");

        modelBuilder.Entity<Costume>(entity =>
        {
            entity.Property(p => p.Price).HasPrecision(10, 2);
            entity.Property(p => p.Deposit).HasPrecision(10, 2);
            entity.Property(p => p.RowVersion).IsRowVersion();
            entity.Property(p => p.ServiceStatus).HasConversion<string>().HasMaxLength(20);
            entity.Property(p => p.Code).HasDefaultValueSql("NEXT VALUE FOR CostumeCodes");
            entity.HasIndex(p => p.Code).IsUnique();
            entity.HasQueryFilter(p=> !p.IsDeleted);
        }
        );
    }

    public DbSet<Costume> Costumes { get; set; }
}
