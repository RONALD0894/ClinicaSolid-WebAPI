namespace ClinicaSolid_WebAPI.Infraestructure.DependencyInjection
{
    // SOLID - SRP: esta clase está pensada como el lugar único para extender el registro de servicios e infraestructura.
    // SOLID - DIP: aquí deberían registrarse interfaces con sus implementaciones mediante métodos de extensión.
    // SOLID - MEJORA NECESARIA: mover los builder.Services.AddScoped/AddDbContext de Program.cs a AddInfraestructura,
    // y llamar esa extensión desde Program.cs, evitaría que la composición principal crezca y mantendría SRP.
    public class ServiceCollectionExtensions
    {
    }
}
