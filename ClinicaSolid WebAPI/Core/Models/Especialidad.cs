namespace ClinicaSolid_WebAPI.Core.Models
{
    // SOLID - SRP: Especialidad contiene solo los datos propios de una especialidad médica.
    // SOLID - ISP/OCP: no necesita interfaces propias mientras no existan clientes con contratos diferentes.
    public class Especialidad
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Descripcion { get; set; } = string.Empty;
    }
}
