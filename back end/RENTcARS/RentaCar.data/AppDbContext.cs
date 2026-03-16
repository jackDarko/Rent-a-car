using Microsoft.EntityFrameworkCore;
using RentaCar.Model;

namespace RentaCar.data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        // Puedes dejarlo como Cars3 si quieres, pero la tabla real es cars3
        public DbSet<Car> Cars3 => Set<Car>();
        public DbSet<Rental> Rentals => Set<Rental>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Car>(entity =>
            {
                // ✅ TABLA REAL
                entity.ToTable("cars3");

                entity.HasKey(x => x.Id);

                entity.Property(x => x.Id).HasColumnName("id");

                entity.Property(x => x.Brand)
                    .HasColumnName("brand")
                    .HasMaxLength(100)
                    .IsRequired();

                entity.Property(x => x.Model)
                    .HasColumnName("model")
                    .HasMaxLength(100)
                    .IsRequired();

                entity.Property(x => x.Year)
                    .HasColumnName("year")
                    .IsRequired();

                entity.Property(x => x.PricePerDay)
                    .HasColumnName("price_per_day")
                    .HasPrecision(10, 2)
                    .IsRequired();

                entity.Property(x => x.Color)
                    .HasColumnName("color")
                    .HasMaxLength(50);

                entity.Property(x => x.Transmission)
                    .HasColumnName("transmission")
                    .HasMaxLength(20)
                    .IsRequired();

                entity.Property(x => x.FuelType)
                    .HasColumnName("fuel_type")
                    .HasMaxLength(20)
                    .IsRequired();

                entity.Property(x => x.Passengers)
                    .HasColumnName("passengers")
                    .IsRequired();

                entity.Property(x => x.ImageUrl)
                    .HasColumnName("image_url");

                entity.Property(x => x.IsActive)
                    .HasColumnName("is_active")
                    .IsRequired();

                entity.Property(x => x.CreatedAt)
                    .HasColumnName("created_at")
                    .IsRequired();

                entity.Property(x => x.UpdatedAt)
                    .HasColumnName("updated_at")
                    .IsRequired();
            });

            modelBuilder.Entity<Rental>(entity =>
            {
                entity.ToTable("rentals");

                entity.HasKey(x => x.Id);

                entity.Property(x => x.Id).HasColumnName("id");

                entity.Property(x => x.CarId)
                    .HasColumnName("car_id")
                    .IsRequired();

                entity.Property(x => x.StartDate)
                    .HasColumnName("start_date")
                    .IsRequired();

                entity.Property(x => x.EndDate)
                    .HasColumnName("end_date")
                    .IsRequired();

                entity.Property(x => x.Returned)
                    .HasColumnName("returned")
                    .IsRequired();

                entity.HasOne(x => x.Car)
                    .WithMany()
                    .HasForeignKey(x => x.CarId);
            });
        }
    }
}