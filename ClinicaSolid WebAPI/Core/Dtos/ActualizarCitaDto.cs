namespace ClinicaSolid_WebAPI.Core.Dtos
{
    // SOLID - SRP e ISP: separa los campos que admite una actualización de los campos de creación y respuesta.
    // SOLID - MEJORA: validar el estado permitido y la fecha en un validador o en CitaService
    // seguiría respetando SRP mejor que colocar reglas HTTP dentro del DTO.
    public class ActualizarCitaDto
    {
        public DateTime FechaHora { get; set; } = DateTime.Now;

        public string? Estado { get; set; }
        public string? Motivo { get; set; }
    }
}
