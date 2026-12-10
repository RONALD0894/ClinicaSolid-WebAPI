namespace ClinicaSolid_WebAPI.Core.Models
{
    // SOLID - SRP: Paciente representa datos básicos del paciente.
    // SOLID - MEJORA: si crecen las reglas (documento, contacto o validaciones), conviene separarlas
    // en validadores o servicios para no convertir el modelo de dominio en una clase multifunción.
    public class Paciente
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Dni { get; set; } = string.Empty;
        public DateTime FechaRegistro { get; set; } = DateTime.MinValue;

    }
}
