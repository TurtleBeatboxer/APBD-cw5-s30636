using CodeFirst.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CodeFirst.Configurations;

public class PcComponentConfiguration : IEntityTypeConfiguration<PcComponent>
{
    public void Configure(EntityTypeBuilder<PcComponent> builder)
    {
        builder.HasKey(p => new { p.PcId, p.ComponentCode });
        
        builder.HasOne(p => p.Component)
            .WithMany(u => u.PcComponents)
            .HasForeignKey(p => p.ComponentCode)
            .OnDelete(DeleteBehavior.Cascade);
        
        builder.HasOne(p => p.Pc)
            .WithMany(p => p.PcComponents)
            .HasForeignKey(p => p.PcId)
            .OnDelete(DeleteBehavior.Cascade);
        
        builder.ToTable("PCComponents");
        
        builder.HasData(new List<PcComponent>()
        {
            new PcComponent() { PcId = 1, ComponentCode = "CPU-INT-01", Amount = 1 },
            new PcComponent() { PcId = 1, ComponentCode = "GPU-AMD-01", Amount = 1 },
            new PcComponent() { PcId = 2, ComponentCode = "RAM-COR-01", Amount = 2 }  
        });
    }
}