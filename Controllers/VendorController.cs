using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ShippingAPI.Data;
using ShippingAPI.DTOs;

namespace ShippingAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class VendorController : ControllerBase
{
    private readonly AppDbContext _db;

    public VendorController(AppDbContext db) => _db = db;

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var vendors = await _db.Vendors
            .Select(v => new VendorDto(v.Id, v.Name, v.Email, v.Phone, v.Address))
            .ToListAsync();
        return Ok(vendors);
    }
}
