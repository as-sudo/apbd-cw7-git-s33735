using System.ComponentModel.DataAnnotations;

namespace apbd_cw7_git_s33735.DTOs;
public record UpsertPcRequestDto(
    [Required] [MaxLength(50)] string Name,
    [Range(0, float.MaxValue)] float Weight,
    int Warranty,
    DateOnly CreatedAt,
    [Range(0, int.MaxValue)] int Stock
);