using ClinicaSolid_WebAPI.Core.Models;

namespace ClinicaSolid_WebAPI.Core.Interfaces
{
    // SOLID - SRP/ISP: define solo las operaciones necesarias para consultar y guardar especialidades.
    // SOLID - DIP/LSP: una implementación EF u otra fuente debe cumplir este contrato sin afectar a sus clientes.
    // SOLID - MEJORA: si un cliente solo consulta, considerar dividir lectura y escritura para aplicar ISP estrictamente.
    public interface IEspecialidadRepository
    {
        Task<IEnumerable<Especialidad>> ObtenerTodosAsync();
        Task<Especialidad?> ObtenerPorIdAsync(int id);
        Task<Especialidad> GuardarAsync(Especialidad especialidad);
    }
}
