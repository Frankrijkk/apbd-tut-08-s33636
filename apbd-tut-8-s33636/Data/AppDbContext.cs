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
    
    DbSet<PC> Pcs { get; set; }
    DbSet<Component> Components { get; set; } 
    DbSet<ComponentType> ComponentTypes { get; set; } 
    DbSet<ComponentManufacturer> ComponentManufacturers { get; set; } 
    DbSet<PCComponent> PCComponents { get; set; }


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
     
        modelBuilder.Entity<ComponentType>().HasData(new List<ComponentType>()
    {
        new ComponentType { Id = 1, Abbreviation = "CPU", Name = "Central Processing Unit" },
        new ComponentType { Id = 2, Abbreviation = "GPU", Name = "Graphics Processing Unit" },
        new ComponentType { Id = 3, Abbreviation = "RAM", Name = "Random Access Memory" }
    });

    modelBuilder.Entity<ComponentManufacturer>().HasData(new List<ComponentManufacturer>()
    {
        new ComponentManufacturer { Id = 1, Abbreviation = "INT", FullName = "Intel Corporation", FoundationDate = new DateOnly(1968, 7, 18) },
        new ComponentManufacturer { Id = 2, Abbreviation = "AMD", FullName = "Advanced Micro Devices", FoundationDate = new DateOnly(1969, 5, 1) },
        new ComponentManufacturer { Id = 3, Abbreviation = "NV", FullName = "Nvidia Corporation", FoundationDate = new DateOnly(1993, 4, 5) }
    });

    modelBuilder.Entity<Component>().HasData(new List<Component>()
    {
        new Component { Code = "CPU-INT-01", Name = "Intel Core i9", Description = "High end processor", ComponentManufacturerId = 1, ComponentTypeId = 1 },
        new Component { Code = "GPU-NVD-99", Name = "RTX 4090", Description = "Top tier graphics card", ComponentManufacturerId = 3, ComponentTypeId = 2 },
        new Component { Code = "RAM-AMD-32", Name = "32GB DDR5", Description = "Fast memory sticks", ComponentManufacturerId = 2, ComponentTypeId = 3 }
    });

    modelBuilder.Entity<PC>().HasData(new List<PC>()
    {
        new PC { Id = 1, Name = "OfficePc", Stock = 15, Warranty = 24, Weight = 5.5f, CreatedAt = new DateTime(2026,5,14,10,10,10)},
        new PC { Id = 2, Name = "GamerPc", Stock = 5, Warranty = 36, Weight = 12.2f, CreatedAt = new DateTime(2026,5,19,10,10,10) },
        new PC { Id = 3, Name = "ServerPc", Stock = 2, Warranty = 48, Weight = 20.0f, CreatedAt = new DateTime(2026,5,24,10,10,10) }
    });

    modelBuilder.Entity<PCComponent>().HasData(new List<PCComponent>()
    {
        new PCComponent { PCId = 1, ComponentCode = "CPU-INT-01", Amount = 1 },
        new PCComponent { PCId = 2, ComponentCode = "GPU-NVD-99", Amount = 1 },
        new PCComponent { PCId = 3, ComponentCode = "RAM-AMD-32", Amount = 4 }
    });
        base.OnModelCreating(modelBuilder);
    }
}