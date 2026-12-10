using ClinicaSolid_WebAPI.Core.Interfaces;
using ClinicaSolid_WebAPI.Infraestructure.Repositorys;
using ClinicaSolid_WebAPI.Core.Services;
using Microsoft.EntityFrameworkCore;
using ClinicaSolid_WebAPI.Infraestructure.Data;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

/*servicio para la BD */
builder.Services.AddDbContext<ApllicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// SOLID - DIP: el contenedor registra abstracciones con sus implementaciones concretas.
// SOLID - SRP: este punto configura dependencias y no contiene lógica de negocio.
// SOLID - OCP/LSP: para sustituir un repositorio, se puede cambiar su mapeo aquí si mantiene la interfaz.
builder.Services.AddScoped<ICitaRepository, CitaRepository>();
builder.Services.AddScoped<ICitaService, CitaService>();
builder.Services.AddScoped<IPacienteRepository, PacienteRepository>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
