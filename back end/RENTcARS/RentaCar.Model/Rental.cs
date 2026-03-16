using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RentaCar.Model
{
    public class Rental
    {
        public int Id { get; set; }

        public Guid CarId { get; set; }

        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }

        public bool Returned { get; set; }

        public Car Car { get; set; } = null!;
    }
}