using apbd_tut_8_s33636.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace apbd_tut_8_s33636.Configurations;

public class ComponentManufacturerConfiguration : IEntityTypeConfiguration<ComponentManufacturer>
{
    public void Configure(EntityTypeBuilder<ComponentManufacturer> builder)
    {
        builder.HasData(new List<ComponentManufacturer>()
        {
            new ComponentManufacturer
            {
                Id = 1, Abbreviation = "INT", FullName = "Intel Corporation", FoundationDate = new DateOnly(1968, 7, 18)
            },
            new ComponentManufacturer
            {
                Id = 2, Abbreviation = "AMD", FullName = "Advanced Micro Devices",
                FoundationDate = new DateOnly(1969, 5, 1)
            },
            new ComponentManufacturer
            {
                Id = 3, Abbreviation = "NV", FullName = "Nvidia Corporation", FoundationDate = new DateOnly(1993, 4, 5)
            }
        });
    }
}