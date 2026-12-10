using ClinicaSolid_WebAPI.Core.Dtos;

namespace ClinicaSolid_WebAPI.Core.Interfaces
{
    // SOLID - SRP: la interfaz describe el caso de uso de citas, separado del almacenamiento.
    // SOLID - ISP: mantiene junto solo el conjunto de operaciones requerido por el controlador de citas.
    // SOLID - DIP: el controlador y el servicio dependen de esta abstracción; para cumplir mejor ISP,
    // si una evolución crea operaciones muy distintas, convendría separar interfaces por caso de uso.
    // SOLID - OCP: nuevas operaciones pueden agregarse mediante una implementación nueva o una interfaz extendida,
    // evitando modificar las implementaciones existentes que no las usan.
    public interface ICitaService
    {
        Task<IEnumerable<CitaResponseDto>> ObtenerTodasAsync();
        Task<CitaResponseDto?> ObtenerPorIdAsync(int id);
        Task<CitaResponseDto> GuardarAsync(CrearCitaDto dto);
        Task<CitaResponseDto> ActualizarAsync(int id, ActualizarCitaDto dto);
        Task<bool> CancelarAsync(int id);
        Task<bool> EliminarAsync(int id);
        
        
    }
}
