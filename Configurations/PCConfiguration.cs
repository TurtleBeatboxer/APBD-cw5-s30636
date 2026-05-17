using CodeFirst.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CodeFirst.Configurations;

public class PCConfiguration : IEntityTypeConfiguration<PC>
{
    public void Configure(EntityTypeBuilder<PC> builder)
    {
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Name).HasMaxLength(50);
        builder.Property(x => x.Weight).HasColumnType("float(5)");
        builder.Property(x => x.Warranty).HasColumnType("int");
        builder.Property(x => x.CreatedAt).HasDefaultValueSql("getutcdate()");
        builder.Property(x => x.Stock).HasColumnType("int");
        
        builder.ToTable("PCs");
        
        builder.HasData(new List<PC>()
        {
            new PC() { Id = 1, Name = "Gamer Pro", Weight = 14.5f, Warranty = 24, CreatedAt = new DateTime(2023, 10, 1), Stock = 15 },
            new PC() { Id = 2, Name = "Office Basic", Weight = 6.2f, Warranty = 36, CreatedAt = new DateTime(2023, 11, 15), Stock = 40 },
            new PC() { Id = 3, Name = "Home Media", Weight = 8.0f, Warranty = 12, CreatedAt = new DateTime(2024, 1, 10), Stock = 5 }
        });
    }
}