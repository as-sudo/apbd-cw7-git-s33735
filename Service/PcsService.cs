using Microsoft.EntityFrameworkCore;
using apbd_cw7_git_s33735.DTOs;
using apbd_cw7_git_s33735.Models;
using apbd_cw7_git_s33735.Data;
using apbd_cw7_git_s33735.Controllers; 

namespace apbd_cw7_git_s33735.Service;

public class PcsService(AppDbContext ctx) : IPcsService
{
    public async Task<IEnumerable<PcResponseDto>> GetAllPcsAsync()
    {
        return await ctx.PCs
            .Select(p => new PcResponseDto(
                p.Id, p.Name, p.Weight, p.Warranty, p.CreatedAt, p.Stock
            )).ToListAsync();
    }

    public async Task<PcDetailsResponseDto> GetPcDetailsAsync(int id)
    {
        var pc = await ctx.PCs
            .Where(p => p.Id == id)
            .Select(p => new PcDetailsResponseDto(
                p.Id, p.Name, p.Weight, p.Warranty, p.CreatedAt, p.Stock,
                p.PCComponents.Select(pcc => new PcComponentElementDto(
                    pcc.Amount,
                    new ComponentDetailsDto(
                        pcc.Components.Code,
                        pcc.Components.Name,
                        pcc.Components.Description ?? string.Empty,
                        new ManufacturerResponseDto(
                            pcc.Components.Manufacturer.Id,
                            pcc.Components.Manufacturer.Abbreviation,
                            pcc.Components.Manufacturer.FullName,
                            pcc.Components.Manufacturer.FoundationDate.ToString("yyyy-MM-dd")
                        ),
                        new ComponentTypeResponseDto(
                            pcc.Components.Type.Id,
                            pcc.Components.Type.Abbreviation,
                            pcc.Components.Type.Name
                        )
                    )
                ))
            )).FirstOrDefaultAsync();

        if (pc == null)
            throw new NotFoundException($"PC with id {id} not found.");

        return pc;
    }

    public async Task<PcResponseDto> CreatePcAsync(UpsertPcRequestDto request)
    {
        var newPc = new MPCs
        {
            Name = request.Name,
            Weight = request.Weight,
            Warranty = request.Warranty,
            CreatedAt = request.CreatedAt,
            Stock = request.Stock
        };

        ctx.PCs.Add(newPc);
        await ctx.SaveChangesAsync();
        
        return new PcResponseDto(newPc.Id, newPc.Name, newPc.Weight, newPc.Warranty, newPc.CreatedAt, newPc.Stock);
    }

    public async Task<PcResponseDto> UpdatePcAsync(int id, UpsertPcRequestDto request)
    {
        var pc = await ctx.PCs.FirstOrDefaultAsync(p => p.Id == id);

        if (pc == null)
            throw new NotFoundException($"PC with id {id} not found.");


        pc.Name = request.Name;
        pc.Weight = request.Weight;
        pc.Warranty = request.Warranty;
        pc.CreatedAt = request.CreatedAt;
        pc.Stock = request.Stock;

        await ctx.SaveChangesAsync();

        return new PcResponseDto(pc.Id, pc.Name, pc.Weight, pc.Warranty, pc.CreatedAt, pc.Stock);
    }
    
    public async Task DeletePcAsync(int id)
    {
        var pc = await ctx.PCs.FirstOrDefaultAsync(p => p.Id == id);

        if (pc == null)
            throw new NotFoundException($"PC with id {id} not found.");

        ctx.PCs.Remove(pc);
        await ctx.SaveChangesAsync();
    }
}