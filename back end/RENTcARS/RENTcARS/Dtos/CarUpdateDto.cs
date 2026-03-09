namespace RENTcARS.Dtos
{
    public class CarUpdateDto
    {
        public string Brand { get; set; } = default!;
        public string Model { get; set; } = default!;
        public int Year { get; set; }
        public decimal PricePerDay { get; set; }

        public string? Color { get; set; }
        public string Transmission { get; set; } = default!;
        public string FuelType { get; set; } = default!;
        public int Passengers { get; set; }

        public string? ImageUrl { get; set; }
        public bool IsActive { get; set; } = true; // opcional: permitir activar/desactivar
    }
}
