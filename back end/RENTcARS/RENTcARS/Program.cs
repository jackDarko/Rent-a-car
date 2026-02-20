using Microsoft.EntityFrameworkCore;
using RentaCar.data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddDbContext<AppDbContext>(options =>
{
    var cs = builder.Configuration.GetConnectionString("Default")
          ?? throw new InvalidOperationException("Falta ConnectionStrings:Default en appsettings.json");

    options.UseNpgsql(cs);
});

var app = builder.Build();

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
