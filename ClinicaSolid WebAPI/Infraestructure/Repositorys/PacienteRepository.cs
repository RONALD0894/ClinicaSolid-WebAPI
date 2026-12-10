using ClinicaSolid_WebAPI.Core.Interfaces;
using ClinicaSolid_WebAPI.Core.Models;
using ClinicaSolid_WebAPI.Infraestructure.Data;
using Microsoft.EntityFrameworkCore;

namespace ClinicaSolid_WebAPI.Infraestructure.Repositorys
{
    // SOLID - SRP: esta implementación solo consulta Paciente mediante EF Core.
    // SOLID - DIP: CitaService depende de IPacienteRepository y no conoce esta clase concreta.
    // SOLID - LSP: una alternativa de almacenamiento puede reemplazarla si respeta IPacienteRepository.
    public class PacienteRepository:IPacienteRepository
    {
        private readonly ApllicationDbContext _context;
        public PacienteRepository(ApllicationDbContext context)
        {
            _context = context;
        }
        public async Task<IEnumerable<Paciente>> ObtenerTodosAsync()
        {
            return await _context.Pacientes.ToListAsync();
        }
        public async Task<Paciente?> ObtenerPorIdAsync(int id)
        {
            return await _context.Pacientes.FindAsync(id);
        }
    }
}
