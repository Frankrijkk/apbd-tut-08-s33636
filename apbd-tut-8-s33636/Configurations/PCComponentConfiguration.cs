using apbd_tut_8_s33636.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace apbd_tut_8_s33636.Configurations;

public class PCComponentConfiguration : IEntityTypeConfiguration<PCComponent>
{
    public void Configure(EntityTypeBuilder<PCComponent> builder)
    {
        builder.HasData(new List<PCComponent>()
        {
            new PCComponent { PCId = 1, ComponentCode = "CPU-INT-01", Amount = 1 },
            new PCComponent { PCId = 2, ComponentCode = "GPU-NVD-99", Amount = 1 },
            new PCComponent { PCId = 3, ComponentCode = "RAM-AMD-32", Amount = 4 }
        });
    }
}