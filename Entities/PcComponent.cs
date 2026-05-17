namespace CodeFirst.Entities;

public class PcComponent
{
    public int PcId { get; set; }
    public string ComponentCode { get; set; }
    public int Amount {get; set;}
    
    public Component Component { get; set; } = null!;
    public PC Pc { get; set; } = null!;
}