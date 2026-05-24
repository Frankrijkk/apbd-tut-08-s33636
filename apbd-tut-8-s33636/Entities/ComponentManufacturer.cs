using System.ComponentModel.DataAnnotations;

namespace apbd_tut_8_s33636.Entities;

public class ComponentManufacturer
{
    
    [Key]
    public int Id { get; set; }
    [Required]
    [MaxLength(30)]
    public string Abbreviation { get; set; }  = string.Empty;
    [Required]
    [MaxLength(300)]
    public string FullName { get; set; } = String.Empty;
    
    public DateOnly FoundationDate { get; set; }
    
    public ICollection<Component> Components { get; set; } = [];
}