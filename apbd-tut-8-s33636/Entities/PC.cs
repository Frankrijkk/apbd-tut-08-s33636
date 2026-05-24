using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace apbd_tut_8_s33636.Entities;


[Table("PCs")]
public class PC
{
    
    [Key]
    public int Id { get; set; }
    [MaxLength(50)]
    public string Name { get; set; } = String.Empty;
    [Column(TypeName = "float(5)")]
    public float Weight { get; set; }
    [Required]
    public int Warranty { get; set; }
    [Required]
    public DateTime CreatedAt { get; set; }
    [Required]
    public int Stock { get; set; }

    
    public ICollection<PCComponent> Components { get; set; } = [];

}