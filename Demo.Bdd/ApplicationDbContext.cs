using Demo.Entity;
using Microsoft.EntityFrameworkCore;

namespace Demo.Bdd;

public class ApplicationDbContext : DbContext
{
    public DbSet<Library> Libraries { get; set; }

    public ApplicationDbContext(DbContextOptions dbContextOptions) : base(dbContextOptions)
    {
        
    }
}
