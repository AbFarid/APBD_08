using APBD_08.DTOs;
using APBD_08.Services;
using Microsoft.AspNetCore.Mvc;

namespace APBD_08.Controllers;

// ReSharper disable InconsistentNaming
[ApiController]
[Route("api/pcs")]
public class PCsController(IPCService _pcService) : ControllerBase {

    [HttpGet]
    public async Task<IActionResult> GetAll() {
        return Ok(await _pcService.GetAllAsync());
    }

    [HttpGet("{id}/components")]
    public async Task<IActionResult> GetByIdWithComponents(int id) {
        var result = await _pcService.GetByIdWithComponentsAsync(id);
        if (result is null) return NotFound();
        return Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] PCRequestDto dto) {
        var result = await _pcService.CreateAsync(dto);
        return CreatedAtAction(nameof(GetAll), new { id = result.Id }, result);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] PCRequestDto dto) {
        var result = await _pcService.UpdateAsync(id, dto);
        if (result is null) return NotFound();
        return Ok(result);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id) {
        var deleted = await _pcService.DeleteAsync(id);
        if (!deleted) return NotFound();
        return NoContent();
    }
}