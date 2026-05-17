using System.ComponentModel.DataAnnotations;

namespace CodeFirst.DTOs;

public class AddPcDto
{
    public string Name { get; set; } = null!;
    public float Weight { get; set; }
    public int Warranty { get; set; }
    public DateTime CreatedAt { get; set; }
    public int Stock { get; set; }
}

public class UpdatePcDto : AddPcDto 
{ 
}