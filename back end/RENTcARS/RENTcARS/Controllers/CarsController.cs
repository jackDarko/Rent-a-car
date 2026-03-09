using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RentaCar.data;
using RentaCar.Model;
using RENTcARS.Dtos;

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

    // POST: /api/cars 
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CarCreateDto dto)
    {
        if (dto.Year < 1990 || dto.Year > DateTime.UtcNow.Year + 1)
            return BadRequest("Year inválido.");

        if (dto.PricePerDay <= 0)
            return BadRequest("PricePerDay debe ser mayor a 0.");

        if (dto.Passengers <= 0)
            return BadRequest("Passengers debe ser mayor a 0.");

        var car = new Car
        {
            Id = Guid.NewGuid(),
            Brand = dto.Brand.Trim(),
            Model = dto.Model.Trim(),
            Year = dto.Year,
            PricePerDay = dto.PricePerDay,
            Color = dto.Color,
            Transmission = dto.Transmission.Trim(),
            FuelType = dto.FuelType.Trim(),
            Passengers = dto.Passengers,
            ImageUrl = dto.ImageUrl,
            IsActive = true,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        _db.Cars3.Add(car);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = car.Id }, car);
    }

    // PUT: /api/cars/{id}
    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] CarUpdateDto dto)
    {
        var car = await _db.Cars3.FirstOrDefaultAsync(c => c.Id == id);
        if (car is null) return NotFound();

        if (dto.Year < 1990 || dto.Year > DateTime.UtcNow.Year + 1)
            return BadRequest("Year inválido.");

        if (dto.PricePerDay <= 0)
            return BadRequest("PricePerDay debe ser mayor a 0.");

        if (dto.Passengers <= 0)
            return BadRequest("Passengers debe ser mayor a 0.");

        car.Brand = dto.Brand.Trim();
        car.Model = dto.Model.Trim();
        car.Year = dto.Year;
        car.PricePerDay = dto.PricePerDay;
        car.Color = dto.Color;
        car.Transmission = dto.Transmission.Trim();
        car.FuelType = dto.FuelType.Trim();
        car.Passengers = dto.Passengers;
        car.ImageUrl = dto.ImageUrl;
        car.IsActive = dto.IsActive;
        car.UpdatedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync();
        return NoContent();
    }


    // DELETE: /api/cars/{id}
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var car = await _db.Cars3.FirstOrDefaultAsync(c => c.Id == id);
        if (car is null) return NotFound();

        car.IsActive = false;
        car.UpdatedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync();
        return NoContent();
    }

    //  softDelete
    [HttpDelete("bulk")]
    public async Task<IActionResult> DeleteBulk([FromBody] List<Guid> ids)
    {
        if (ids is null || ids.Count == 0)
            return BadRequest("Debes enviar una lista de ids.");

        // Traemos los autos existentes
        var cars = await _db.Cars3
            .Where(c => ids.Contains(c.Id))
            .ToListAsync();

        if (cars.Count == 0)
            return NotFound("No se encontró ningún carro con esos ids.");

        // Soft delete
        foreach (var car in cars)
        {
            car.IsActive = false;
            car.UpdatedAt = DateTime.UtcNow;
        }

        await _db.SaveChangesAsync();

        // Puedes devolver cuántos se afectaron
        return Ok(new { requested = ids.Count, updated = cars.Count });
    }

}

