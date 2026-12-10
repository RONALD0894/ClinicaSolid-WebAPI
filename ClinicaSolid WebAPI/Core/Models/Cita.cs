

namespace ClinicaSolid_WebAPI.Core.Models
{
    // SOLID - SRP: Cita representa los datos de una cita médica. No contiene validaciones ni acceso a base de datos.
    // SOLID - ISP/OCP/LSP: este modelo no necesita interfaces ni herencia en su estado actual.
    // OCP: si se requieren tipos especiales de cita, conviene crear extensiones mediante composición o nuevas clases,
    // en lugar de agregar muchos condicionales dentro de Cita.
    public class Cita
    {
        public int Id { get; set; }
        public DateTime FechaHora { get; set; }
        public string Estado { get; set; } = "Programada";
        public int MedicoId { get; set; }
        public int PacienteId { get; set; }
        public string? Motivo { get; set; } 

        public Paciente? Paciente { get; set; } 
        public Medico? Medico { get; set; }

    }
}
