using Microsoft.EntityFrameworkCore;
using RentaCar.data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

    var origenespermitidos = builder.Configuration.GetValue<string>("OrigenesPermitidos")!.Split(",");

//builder for conexion made by jack no IA  JACK!!!!!!!
builder.Services.AddCors(opciones =>
{
    opciones.AddDefaultPolicy(politica =>
    {
        politica.WithOrigins(origenespermitidos).AllowAnyHeader().AllowAnyMethod();
    });
});

builder.Services.AddDbContext<AppDbContext>(options =>
{
    var cs = builder.Configuration.GetConnectionString("Default")
          ?? throw new InvalidOperationException("Falta ConnectionStrings:Default en appsettings.json");

    options.UseNpgsql(cs);
});

var app = builder.Build();

app.UseHttpsRedirection();
//Use of the cors created with permitted origins (Angular default URL that is not for production)
app.UseCors();

app.UseAuthorization();

app.MapControllers();

app.Run();
