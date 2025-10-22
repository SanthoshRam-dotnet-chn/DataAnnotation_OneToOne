using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

public class AppDbContext : DbContext
{
    public DbSet<User> Users { get; set; }
    public DbSet<Passport> Passports { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlServer("Server=ENCAPJCHNLT0138;Database=OneToOneDataAnnotationsDb;Trusted_Connection=True;TrustServerCertificate=True;");
    }
}
