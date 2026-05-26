using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ShippingAPI.Data;
using ShippingAPI.DTOs;

namespace ShippingAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MaterialController : ControllerBase
{
    private readonly AppDbContext _db;

    public MaterialController(AppDbContext db) => _db = db;

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var materials = await _db.Materials
            .Select(m => new MaterialDto(m.Id, m.Name, m.Unit))
            .ToListAsync();
        return Ok(materials);
    }
}
