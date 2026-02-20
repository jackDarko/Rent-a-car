using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RentaCar.data;

namespace RENTCARS.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CarsController : ControllerBase
{
    private readonly AppDbContext _db;

    public CarsController(AppDbContext db)
    {
        _db = db;
    }

    // GET: /api/cars
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var cars = await _db.Cars3
            .Where(c => c.IsActive)
            .OrderBy(c => c.Brand)
            .ThenBy(c => c.Model)
            .ToListAsync();

        return Ok(cars);
    }

    // GET: /api/cars/{id}
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var car = await _db.Cars3.FirstOrDefaultAsync(c => c.Id == id && c.IsActive);
        if (car is null) return NotFound();

        return Ok(car);
    }

    [HttpGet("filter")]
    public async Task<IActionResult> Filter(decimal? minPrice, decimal? maxPrice)
    {
        var query = _db.Cars3.Where(c => c.IsActive);

        if (minPrice.HasValue)
            query = query.Where(c => c.PricePerDay >= minPrice.Value);

        if (maxPrice.HasValue)
            query = query.Where(c => c.PricePerDay <= maxPrice.Value);

        var cars = await query
            .OrderBy(c => c.PricePerDay)
            .ToListAsync();

        return Ok(cars);
    }
}

