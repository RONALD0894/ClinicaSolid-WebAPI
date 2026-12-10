using ClinicaSolid_WebAPI.Core.Dtos;
using ClinicaSolid_WebAPI.Core.Interfaces;
using ClinicaSolid_WebAPI.Core.Models;


namespace ClinicaSolid_WebAPI.Core.Services
{
    // SOLID - SRP: CitaService concentra las reglas de uso relacionadas con citas y evita que el controlador acceda a EF.
    // SOLID - DIP: depende de las interfaces ICitaRepository e IPacienteRepository, no de implementaciones concretas.
    // SOLID - ISP: usa interfaces pequeñas con solo las operaciones que necesita.
    // SOLID - OCP: para cambiar una regla sin modificar otros puntos, podría extraerse una regla o servicio especializado.
    public class CitaService(ICitaRepository repository,IPacienteRepository pacienteRepository) : ICitaService
    {
        // SOLID - SRP y DIP: delega el acceso a datos en el repositorio y convierte el resultado a DTO.
        // SOLID - LSP: aquí no hay herencia; toda implementación reemplazable de ICitaRepository debe cumplir su contrato.
        public async Task<IEnumerable<CitaResponseDto>> ObtenerTodasAsync()
        {
            //Esta linea llama al método ObtenerTodasAsync del ICitaRepository, que es el encargado de acceder a la base de datos y obtener todas las citas almacenadas. El resultado es una lista de objetos Cita.
            var citas = await repository.ObtenerTodasAsync();
            return citas.Select(MapToDto);
        }

        public async Task<CitaResponseDto?> ObtenerPorIdAsync(int id)
        {
            var cita = await repository.ObtenerPorIdAsync(id);
            return cita is null ? null : MapToDto(cita);
        }

        public async Task<CitaResponseDto> GuardarAsync(CrearCitaDto dto)
        {
            if (dto.Fecha <= DateTime.UtcNow)
                throw new ArgumentException("La fecha de la cita debe ser futura.");

            if(await pacienteRepository.ObtenerPorIdAsync(dto.PacienteId) is not Paciente paciente)
                throw new ArgumentException("Paciente no encontrado.");

            var nuevaCita = new Cita
            { 
                PacienteId = dto.PacienteId,
                FechaHora = dto.Fecha,
                Motivo = dto.Motivo,
                Estado = "Programada"
            };

            var creada = await repository.GuardarAsync(nuevaCita);
            return MapToDto(creada);
        }

        public async Task<bool> CancelarAsync(int id)
        {
            var cita = await repository.ObtenerPorIdAsync(id);
            if (cita is null) return false;

            cita.Estado = "Cancelada";
            await repository.GuardarAsync(cita);
            return true;
        }

        public async Task<CitaResponseDto> ActualizarAsync(int id, ActualizarCitaDto dto)
        {
            var cita = await repository.ObtenerPorIdAsync(id);
            if (cita is null) throw new ArgumentException("Cita no encontrada.");
            cita.FechaHora = dto.FechaHora;
            cita.Estado = dto.Estado ?? cita.Estado;
            cita.Motivo = dto.Motivo ?? cita.Motivo;
            await repository.GuardarAsync(cita);
            return MapToDto(cita);
        }

        public async Task<bool> EliminarAsync(int id)
        {
            var cita = await repository.ObtenerPorIdAsync(id);
            if (cita is null) return false;
            await repository.EliminarAsync(id);
            return true;
        }

        private static CitaResponseDto MapToDto(Cita cita) =>
            new CitaResponseDto
        {
            Id = cita.Id,
            PacienteId = cita.PacienteId,
            MedicoId = cita.MedicoId,
            Fecha = cita.FechaHora,
            Motivo = cita.Motivo,
            Estado = cita.Estado
        };
    }
}