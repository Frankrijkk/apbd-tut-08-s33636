using apbd_tut_8_s33636.Entities;

namespace apbd_tut_8_s33636.DTOs;

public class PCComponentsDto
{
    public int Id { get; set; }
    public string Name { get; set; } = String.Empty;
    public float Weight { get; set; }
    public int Warranty { get; set; }
    public DateTime CreatedAt { get; set; }
    public int Stock { get; set; }
    public HashSet<ComponentAmountDto> Components { get; set; } = new HashSet<ComponentAmountDto>();
}