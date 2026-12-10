namespace ClinicaSolid_WebAPI.Core.Models
{
    // SOLID - SRP: Sede representa únicamente la ubicación y los datos básicos de una sucursal.
    // SOLID - OCP: extensiones geográficas deberían agregarse mediante nuevas propiedades o composiciones,
    // sin mezclar transporte o persistencia dentro de la entidad.
    public class Sede
    {
        public int Id { get; set; }
        public string NombreSucursal { get; set; } = string.Empty;
        public string Direccion { get; set; } = string.Empty;

    }
}
