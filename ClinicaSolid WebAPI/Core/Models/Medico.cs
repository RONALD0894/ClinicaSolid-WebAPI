namespace ClinicaSolid_WebAPI.Core.Models
{
    // SOLID - SRP: Medico representa la entidad del médico y sus relaciones persistidas.
    // SOLID - LSP: no usa herencia; si se crean especializaciones de médico, deben respetar el contrato base.
    public class Medico
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Apellidos { get; set; } = string.Empty;
        public string NumeroColegiatura { get; set; } = string.Empty;
        public int EspecialidadId { get; set; }
        public int SedeId { get; set; }
        public Especialidad? Especialidad { get; set; }
        public Sede? Sede { get; set; }
    }
}
    