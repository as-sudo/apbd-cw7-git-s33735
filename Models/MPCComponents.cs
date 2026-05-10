using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using apbd_cw7_git_s33735.DTOs;
using Microsoft.EntityFrameworkCore;

namespace apbd_cw7_git_s33735.Models;
[Table("PCComponents")]

public class MPCComponents
{

    [MaxLength(10)]
    public string CodeId { get; set; } = string.Empty; 

    public int IdPc { get; set; }


    public int Amount { get; set; }


    [ForeignKey(nameof(CodeId))]
    public virtual MComponents Components { get; set; } = null!;

    [ForeignKey(nameof(IdPc))]
    public virtual MPCs PC { get; set; } = null!; 
}