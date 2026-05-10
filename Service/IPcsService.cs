using Microsoft.EntityFrameworkCore;
using apbd_cw7_git_s33735.Models;
using apbd_cw7_git_s33735.DTOs;

namespace apbd_cw7_git_s33735.Service;

public interface IPcsService
{
    Task<IEnumerable<PcResponseDto>> GetAllPcsAsync();
    Task<PcDetailsResponseDto> GetPcDetailsAsync(int id);
    Task<PcResponseDto> CreatePcAsync(UpsertPcRequestDto request);
    Task<PcResponseDto> UpdatePcAsync(int id, UpsertPcRequestDto request);
    Task DeletePcAsync(int id);
}