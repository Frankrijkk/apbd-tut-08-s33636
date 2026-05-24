using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace apbd_tut_8_s33636.Entities;

public class Component
{
    
    [Key]
    [Column(TypeName = "char(10)")]
    [MaxLength(10)]
    public string Code { get; set; } = String.Empty;
    [MaxLength(300)]
    [Required]
    public string Name { get; set; } = String.Empty;
    [Required]
    public string Description { get; set; } = String.Empty;
    [Required]
    public int ComponentManufacturerId { get; set; }
    [Required]
    public int ComponentTypeId { get; set; }
    
    [ForeignKey("ComponentManufacturerId")]
    public ComponentManufacturer ComponentManufacturer { get; set; } = null!;
    [ForeignKey("ComponentTypeId")]
    public ComponentType ComponentType { get; set; } = null!;
    
}