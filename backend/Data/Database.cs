using Microsoft.EntityFrameworkCore;
using Backend.Models;

namespace Backend.Data;

// Context that is used to perform database queries with.
public class DB : DbContext
{
  public DbSet<URL> URLs { get; set; }

  protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
  {
    optionsBuilder.UseInMemoryDatabase(
        "development_db");
  }
}
