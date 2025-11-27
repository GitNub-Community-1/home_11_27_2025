using HomeWork_11_27_2025.Entity;
using Microsoft.EntityFrameworkCore;
using Group = System.Text.RegularExpressions.Group;

namespace HomeWork_11_27_2025.Data;
public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : DbContext(options)
{
    public DbSet<HomeWork_11_27_2025.Entity.Group> Groups { get; set; }
    public DbSet<Participant> Participants  { get; set; }
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Participant>()
            .HasIndex(p => p.Email)
            .IsUnique(); 
        
        modelBuilder.Entity<HomeWork_11_27_2025.Entity.Group>()
            .HasIndex(g => g.GroupNick);
            
    }
}
