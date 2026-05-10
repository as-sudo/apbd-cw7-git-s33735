namespace apbd_cw7_git_s33735.DTOs;

public record ComponentDetailsDto(
    string Code,
    string Name,
    string Description,
    ManufacturerResponseDto Manufacturer,
    ComponentTypeResponseDto Type
);