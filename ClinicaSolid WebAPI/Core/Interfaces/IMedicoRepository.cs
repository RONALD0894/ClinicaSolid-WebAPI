using ClinicaSolid_WebAPI.Core.Models;

namespace ClinicaSolid_WebAPI.Core.Interfaces
{
    // SOLID - SRP/ISP: concentra únicamente las operaciones básicas de acceso a médicos.
    // SOLID - DIP/LSP: los clientes deberían depender de esta abstracción y sustituir implementaciones sin cambios.
    // SOLID - OCP: consultas nuevas pueden agregarse por una extensión del contrato o una interfaz específica.
    public interface IMedicoRepository
    {
        Task<IEnumerable<Medico>> ObtenerTodosAsync();
        Task<Medico?> ObtenerPorIdAsync(int id);
        Task<Medico> GuardarAsync(Medico medico);
    }
}
