using Microsoft.AspNetCore.Mvc;
using ShippingAPI.DTOs;
using ShippingAPI.Services;

namespace ShippingAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class POController : ControllerBase
{
    private readonly IPOService _service;

    public POController(IPOService service) => _service = service;

    // GET api/po
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] string? status)
    {
        var list = await _service.GetAllAsync(status);
        return Ok(list);
    }

    // GET api/po/5
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var po = await _service.GetByIdAsync(id);
        return po is null ? NotFound() : Ok(po);
    }

    // POST api/po
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreatePORequest request)
    {
        try
        {
            var po = await _service.CreateAsync(request);
            return CreatedAtAction(nameof(GetById), new { id = po.Id }, po);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { error = ex.Message });
        }
    }

    // PATCH api/po/5/status
    [HttpPatch("{id:int}/status")]
    public async Task<IActionResult> UpdateStatus(int id, [FromBody] UpdatePOStatusRequest request)
    {
        try
        {
            var po = await _service.UpdateStatusAsync(id, request.Status);
            return po is null ? NotFound() : Ok(po);
        }
        catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
        {
            return BadRequest(new { error = ex.Message });
        }
    }
}
