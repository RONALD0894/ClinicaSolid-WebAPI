using Microsoft.EntityFrameworkCore;
using ClinicaSolid_WebAPI.Core.Models;



namespace ClinicaSolid_WebAPI.Infraestructure.Data
{
    // SOLID - SRP: DbContext configura y administra el acceso EF Core de las entidades persistidas.
    // SOLID - DIP: los repositorios dependen de esta infraestructura a través de DI.
    // SOLID - OCP: cambiar tablas o relaciones debe resolverse preferentemente con configuración EF,
    // sin mover reglas de negocio al contexto.
    public class ApllicationDbContext:DbContext
    {
        public ApllicationDbContext(
            DbContextOptions<ApllicationDbContext> options
            ) : base(options) { }

        public DbSet<Cita> Citas { get; set; }
        public DbSet<Especialidad> Especialistas { get; set; }
        public DbSet<Medico> Medicos { get; set; }
        public DbSet<Paciente> Pacientes { get; set; }
        public DbSet<Sede> Sedes { get; set; }
        public DbSet<Usuario> Usuarios { get; set; }

    }
}
