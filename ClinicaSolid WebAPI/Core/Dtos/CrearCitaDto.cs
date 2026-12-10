namespace ClinicaSolid_WebAPI.Core.Dtos
{
    // SOLID - SRP: este DTO transporta únicamente los datos requeridos para crear una cita.
    // SOLID - ISP: evita exponer al cliente campos internos del modelo o respuestas innecesarias.
    public class CrearCitaDto
    {
        public int Id { get; set; }
        public int PacienteId { get; set; } = 0;
        public DateTime Fecha { get; set; }
        public string Motivo { get; set; } = string.Empty;



    }
}
