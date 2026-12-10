using ClinicaSolid_WebAPI.Core.Dtos;
using ClinicaSolid_WebAPI.Core.Models;

namespace ClinicaSolid_WebAPI.Core.Interfaces
{
    // SOLID - SRP: esta interfaz abstrae únicamente el almacenamiento y consulta de citas.
    // SOLID - DIP: los componentes de alto nivel dependen de ICitaRepository, no de CitaRepository.
    // SOLID - ISP - MEJORA NECESARIA: contiene ActualizarAsync y CancelarAsync que hoy no usa CitaService.
    // Para una segregación más estricta, revisar si clientes distintos necesitan operaciones separadas;
    // si no, también pueden eliminarse del contrato para que ninguna implementación reciba métodos innecesarios.
    // SOLID - LSP: toda implementación debe devolver y comportarse igual que este contrato de datos.
    public interface ICitaRepository
    {
       
        Task<IEnumerable<Cita>> ObtenerTodasAsync();
        Task<Cita?> ObtenerPorIdAsync(int id);
        Task<Cita> GuardarAsync(Cita cita);
        Task<Cita> ActualizarAsync(Cita cita);
        Task<bool> CancelarAsync(int id);
        Task<bool> EliminarAsync(int id);
       
    }
}
