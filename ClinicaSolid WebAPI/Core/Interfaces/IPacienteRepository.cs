using ClinicaSolid_WebAPI.Core.Models;

namespace ClinicaSolid_WebAPI.Core.Interfaces
{
    // SOLID - SRP/ISP: la abstracción está limitada a consultas necesarias de Paciente.
    // SOLID - DIP: permite que CitaService valide pacientes sin depender de EF Core.
    // SOLID - OCP/LSP: nuevas fuentes de datos deben implementar este contrato sin cambiar CitaService.
    public interface IPacienteRepository
    {
       Task<Paciente?> ObtenerPorIdAsync(int id);
       Task<IEnumerable<Paciente>> ObtenerTodosAsync();
    }
}
