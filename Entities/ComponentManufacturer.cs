namespace CodeFirst.Entities;

public class ComponentManufacturer
{
    public int Id { get; set; }
    public String Abbeviation {get; set;}
    public String FullName { get; set; }
    public DateTime FoundationDate { get; set; }
    
    public ICollection<Component> Components { get; set; } = [];
}