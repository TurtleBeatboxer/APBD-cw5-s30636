using CodeFirst.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CodeFirst.Configurations;

public class ComponentTypeConfiguration : IEntityTypeConfiguration<ComponentType>
{
    public void Configure(EntityTypeBuilder<ComponentType> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Abbreviation).HasMaxLength(30);
        builder.Property(x => x.Name).HasMaxLength(150);

        builder.ToTable("ComponentTypes"); 


        builder.HasData(new List<ComponentType>()
        {
            new ComponentType() { Id = 1, Abbreviation = "CPU", Name = "Procesor" },
            new ComponentType() { Id = 2, Abbreviation = "GPU", Name = "Karta graficzna" },
            new ComponentType() { Id = 3, Abbreviation = "RAM", Name = "Pamięć operacyjna RAM" }
        });
    }
}