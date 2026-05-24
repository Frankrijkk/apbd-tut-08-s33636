using apbd_tut_8_s33636.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace apbd_tut_8_s33636.Configurations;

public class ComponentConfiguration : IEntityTypeConfiguration<Component>
{
    public void Configure(EntityTypeBuilder<Component> builder)
    {
        builder.HasData(new List<Component>()
        {
            new Component
            {
                Code = "CPU-INT-01", Name = "Intel Core i9", Description = "High end processor",
                ComponentManufacturerId = 1, ComponentTypeId = 1
            },
            new Component
            {
                Code = "GPU-NVD-99", Name = "RTX 4090", Description = "Top tier graphics card",
                ComponentManufacturerId = 3, ComponentTypeId = 2
            },
            new Component
            {
                Code = "RAM-AMD-32", Name = "32GB DDR5", Description = "Fast memory sticks",
                ComponentManufacturerId = 2, ComponentTypeId = 3
            }
        });
    }
    
}