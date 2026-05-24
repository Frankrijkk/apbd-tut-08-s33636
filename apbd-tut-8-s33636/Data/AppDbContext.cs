using apbd_tut_8_s33636.Entities;
using Microsoft.EntityFrameworkCore;

namespace apbd_tut_8_s33636.Data;

public class AppDbContext : DbContext
{
    protected AppDbContext()
    {
    }

    public AppDbContext(DbContextOptions options) : base(options)
    {
    }
    
    public DbSet<PC> Pcs { get; set; }
    public DbSet<Component> Components { get; set; } 
    public DbSet<ComponentType> ComponentTypes { get; set; } 
    public DbSet<ComponentManufacturer> ComponentManufacturers { get; set; } 
    public DbSet<PCComponent> PCComponents { get; set; }


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
        
        base.OnModelCreating(modelBuilder);
    }
}