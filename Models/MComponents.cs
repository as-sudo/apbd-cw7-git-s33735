using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using apbd_cw7_git_s33735.DTOs;
using Microsoft.EntityFrameworkCore;

namespace apbd_cw7_git_s33735.Models;

[Table("MComponents")]
public class MComponents
{
    [Key]
    [MaxLength(10)]
    public string Code { get; set; } = string.Empty; 

    [MaxLength(300)]
    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }

    public int ComponentManufacturersId { get; set; }
    public int ComponentTypesId { get; set; }

    [ForeignKey(nameof(ComponentManufacturersId))]
    public virtual ComponentManufacturers Manufacturer { get; set; } = null!;

    [ForeignKey(nameof(ComponentTypesId))]
    public virtual ComponentTypes Type { get; set; } = null!;

     public virtual ICollection<MPCComponents> PCComponents { get; set; } = new List<MPCComponents>();
}