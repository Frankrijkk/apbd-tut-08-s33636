using System.ComponentModel.DataAnnotations;

namespace apbd_tut_8_s33636.Entities;

public class ComponentType
{
    [Key]
    public int Id { get; set; }
    [MaxLength(30)]
    public string Abbreviation { get; set; } =  string.Empty;
    [MaxLength(150)]
    public string Name { get; set; } = String.Empty;
    
    public ICollection<Component> Components { get; set; } = [];
}