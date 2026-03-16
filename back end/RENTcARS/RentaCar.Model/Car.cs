using System;
using System.Collections.Generic;
using System.Text;

namespace RentaCar.Model;

public class Car
{
    public Guid Id { get; set; }

    public string Brand { get; set; } = default!;
    public string Model { get; set; } = default!;
    public int Year { get; set; }

    public decimal PricePerDay { get; set; }

    public string? Color { get; set; }

    public string Transmission { get; set; } = default!;
    public string FuelType { get; set; } = default!;
    public int Passengers { get; set; }

    public string? ImageUrl { get; set; }

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    public ICollection<Rental> Rentals { get; set; } = new List<Rental>();
}