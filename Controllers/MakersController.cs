
using Kolokwium.DTOs;
using Kolokwium.Services;
using Microsoft.AspNetCore.Mvc;

namespace Kolokwium.Controllers;

[ApiController]
[Route("api/makers")]
public class MakersController : ControllerBase
{
    private readonly IDbService _dbService;

    public MakersController(IDbService dbService)
    {
        _dbService = dbService;
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> Get(int id)
    {
        var maker = await _dbService.GetMakerAsync(id);
        if (maker is null) return NotFound();
        return Ok(maker);
    }

    [HttpPost]
    public async Task<IActionResult> Post(CreateMakerDto dto)
    {
        await _dbService.CreateMakerAsync(dto);
        return Created("", null);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Put(int id, UpdateMakerDto dto)
    {
        var ok = await _dbService.UpdateMakerAsync(id, dto);
        if (!ok) return NotFound();
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var ok = await _dbService.DeleteMakerAsync(id);
        if (!ok) return NotFound();
        return NoContent();
    }
}
