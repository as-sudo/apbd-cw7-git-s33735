using Microsoft.AspNetCore.Mvc;
using apbd_cw7_git_s33735.DTOs;
using apbd_cw7_git_s33735.Service;

namespace apbd_cw7_git_s33735.Controllers;

[ApiController]
[Route("api/pcs")]
public class PcsController(IPcsService service) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAllPcs()
    {
        return Ok(await service.GetAllPcsAsync());
    }

    [HttpGet("{id:int}/components")]
    public async Task<IActionResult> GetPcDetails(int id)
    {
        try
        {
            return Ok(await service.GetPcDetailsAsync(id));
        }
        catch (NotFoundException e)
        {
            return NotFound(e.Message);
        }
    }

    [HttpPost]
    public async Task<IActionResult> CreatePc(UpsertPcRequestDto request)
    {
        var result = await service.CreatePcAsync(request);
        return CreatedAtAction(nameof(GetPcDetails), new { id = result.Id }, result);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdatePc(int id, UpsertPcRequestDto request)
    {
        try
        {
            var result = await service.UpdatePcAsync(id, request);
            return Ok(result);
        }
        catch (NotFoundException e)
        {
            return NotFound(e.Message);
        }
    }
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeletePc(int id)
    {
        try
        {
            await service.DeletePcAsync(id);
            return NoContent(); 
        }
        catch (NotFoundException e)
        {
            return NotFound(e.Message); 
        }
    }
}