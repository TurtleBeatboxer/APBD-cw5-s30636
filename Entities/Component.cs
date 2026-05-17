namespace CodeFirst.Entities;

public class Component
{
    public string Code { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    
    public int ComponentTypeId { get; set; }
    public int ComponentManufacturerId { get; set; }
    
    public ComponentManufacturer ComponentManufacturer { get; set; } = null!;
    public ComponentType ComponentType { get; set; } = null!;
    
    public ICollection<PcComponent> PcComponents { get; set; } = [];
}