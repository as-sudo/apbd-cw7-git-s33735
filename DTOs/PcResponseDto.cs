namespace apbd_cw7_git_s33735.DTOs;
public record PcResponseDto(
    int Id,
    string Name,
    float Weight,
    int Warranty,
    DateOnly CreatedAt,
    int Stock
);