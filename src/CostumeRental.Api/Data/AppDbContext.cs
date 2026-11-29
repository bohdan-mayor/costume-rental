using Microsoft.EntityFrameworkCore;
using CostumeRental.Api.Models;

namespace CostumeRental.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
        
    }

    public DbSet<Costume> Costumes { get; set; }
}
