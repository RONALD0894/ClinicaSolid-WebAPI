using ClinicaSolid_WebAPI.Core.Interfaces;
using Microsoft.EntityFrameworkCore;
using ClinicaSolid_WebAPI.Core.Models;
using ClinicaSolid_WebAPI.Infraestructure.Data;



namespace ClinicaSolid_WebAPI.Infraestructure.Repositorys
{
    // SOLID - SRP: administra únicamente la persistencia de Especialidad.
    // SOLID - DIP/LSP: implementa IEspecialidadRepository y puede reemplazarse respetando su contrato.
    // SOLID - MEJORA DE DI: registrar esta implementación en Program.cs si se consume mediante DI.
    public class EspecialistadRepository : IEspecialidadRepository
    {
        private readonly ApllicationDbContext _context;
        public EspecialistadRepository(ApllicationDbContext context)
        {
            _context = context;
        }
        public async Task<IEnumerable<Especialidad>> ObtenerTodosAsync()
        {
            return await _context.Especialistas.ToListAsync();
        }
        public async Task<Especialidad?> ObtenerPorIdAsync(int id)
        {
            return await _context.Especialistas.FindAsync(id);
        }
        public async Task<Especialidad> GuardarAsync(Especialidad especialidad)
        {
            await _context.Especialistas.AddAsync(especialidad);
            await _context.SaveChangesAsync();
            return especialidad;
        }

    }
}
