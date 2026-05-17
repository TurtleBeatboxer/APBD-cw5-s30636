using CodeFirst.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CodeFirst.Configurations;

public class ComponentConfiguration : IEntityTypeConfiguration<Component>
{
    public void Configure(EntityTypeBuilder<Component> builder)
    {
        builder.HasKey(c => c.Code);
        builder.Property(c => c.Code).HasColumnType("char(10)");
        builder.Property(c => c.Name).HasMaxLength(300);
        builder.Property(c => c.Description);
        builder.HasOne(c => c.ComponentType)
            .WithMany(p => p.Components)
            .HasForeignKey(c => c.ComponentTypeId)
            .OnDelete(DeleteBehavior.Cascade);
        
        builder.HasOne(c => c.ComponentManufacturer)
            .WithMany(cm => cm.Components)
            .HasForeignKey(c => c.ComponentManufacturerId)
            .OnDelete(DeleteBehavior.Cascade);
        
        builder.ToTable("Components");
        
        builder.HasData(new List<Component>()
        {
            new Component() { Code = "CPU-INT-01", Name = "Intel Core i7-13700K", Description = "Wydajny procesor", ComponentTypeId = 1, ComponentManufacturerId = 1 },
            new Component() { Code = "GPU-AMD-01", Name = "Radeon RX 7900 XTX", Description = "Karta graficzna do gier", ComponentTypeId = 2, ComponentManufacturerId = 2 },
            new Component() { Code = "RAM-COR-01", Name = "Corsair Vengeance 32GB", Description = "Szybka pamięć DDR5", ComponentTypeId = 3, ComponentManufacturerId = 3 }
        });
    }
}