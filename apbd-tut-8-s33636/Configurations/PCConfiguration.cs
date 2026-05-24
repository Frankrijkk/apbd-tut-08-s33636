using apbd_tut_8_s33636.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace apbd_tut_8_s33636.Configurations;

public class PCConfiguration : IEntityTypeConfiguration<PC>
{
    public void Configure(EntityTypeBuilder<PC> builder)
    {

        builder.HasData(new List<PC>()
        {
            new PC
            {
                Id = 1, Name = "OfficePc", Stock = 15, Warranty = 24, Weight = 5.5f,
                CreatedAt = new DateTime(2026, 5, 14, 10, 10, 10)
            },
            new PC
            {
                Id = 2, Name = "GamerPc", Stock = 5, Warranty = 36, Weight = 12.2f,
                CreatedAt = new DateTime(2026, 5, 19, 10, 10, 10)
            },
            new PC
            {
                Id = 3, Name = "ServerPc", Stock = 2, Warranty = 48, Weight = 20.0f,
                CreatedAt = new DateTime(2026, 5, 24, 10, 10, 10)
            }
        });
    }
    
    
}