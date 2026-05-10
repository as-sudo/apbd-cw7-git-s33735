using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace apbd_cw7_git_s33735.Models;

[Table("PCs")]
public class MPCs
{
    [Key]
    public int Id {get; set;}
    [MaxLength(50)]
    public string Name {get; set;} = string.Empty;
    [Range(0,5)]
    public float Weight {get; set;}
    public int Warranty {get; set;}
    public DateOnly CreatedAt {get; set;}
    public int Stock {get; set;}
    public virtual ICollection<MPCComponents> PCComponents { get; set; } = new List<MPCComponents>();
}