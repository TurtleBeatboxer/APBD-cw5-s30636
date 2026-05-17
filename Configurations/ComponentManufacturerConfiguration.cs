using CodeFirst.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CodeFirst.Configurations;

public class ComponentManufacturerConfiguration : IEntityTypeConfiguration<ComponentManufacturer>
{
    public void Configure(EntityTypeBuilder<ComponentManufacturer> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Abbeviation).HasMaxLength(30);
        builder.Property(x => x.FullName).HasMaxLength(300);
        builder.Property(x => x.FoundationDate).HasColumnType("date");
        
        builder.ToTable("ComponentManufacturers");
        
        builder.HasData(new List<ComponentManufacturer>()
        {
            new ComponentManufacturer() { Id = 1, Abbeviation = "INT", FullName = "Intel Corporation", FoundationDate = new DateTime(1968, 7, 18) },
            new ComponentManufacturer() { Id = 2, Abbeviation = "AMD", FullName = "Advanced Micro Devices", FoundationDate = new DateTime(1969, 5, 1) },
            new ComponentManufacturer() { Id = 3, Abbeviation = "COR", FullName = "Corsair Components", FoundationDate = new DateTime(1994, 1, 1) }
        });
    }
}