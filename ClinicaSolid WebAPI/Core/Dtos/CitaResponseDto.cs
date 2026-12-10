namespace ClinicaSolid_WebAPI.Core.Dtos
{
    // SOLID - SRP: este DTO define solo el contrato de datos devuelto al cliente.
    // SOLID - ISP: separa el formato de salida de CrearCitaDto y ActualizarCitaDto.
    // SOLID - OCP: permitir nuevos formatos puede hacerse con otro DTO o proyección,
    // sin modificar internamente la entidad Cita.
    public class CitaResponseDto
    {
       public  int Id { get; set; }
        public  int PacienteId { get; set; }
        public  int MedicoId { get; set; }
        public  DateTime Fecha { get; set; }
        public  string Motivo { get; set; } = string.Empty;
        public  string Estado { get; set; } = string.Empty;
    }
}
