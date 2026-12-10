using ClinicaSolid_WebAPI.Core.Interfaces;
using Microsoft.EntityFrameworkCore;
using ClinicaSolid_WebAPI.Core.Models;
using ClinicaSolid_WebAPI.Infraestructure.Data;



namespace ClinicaSolid_WebAPI.Infraestructure.Repositorys
{
    // SOLID - SRP: administra únicamente la persistencia de Medico.
    // SOLID - DIP/LSP: implementa IMedicoRepository y puede reemplazarse sin alterar a sus clientes.
    // SOLID - MEJORA DE DI: registrar esta implementación en Program.cs si se consume mediante DI.
    public class MedicoRepository : IMedicoRepository
    {
        private readonly ApllicationDbContext _context;
        public MedicoRepository(ApllicationDbContext context)
        {
            _context = context;
        }
        public async Task<IEnumerable<Medico>> ObtenerTodosAsync()
        {
            return await _context.Medicos.ToListAsync();
        }
        public async Task<Medico?> ObtenerPorIdAsync(int id)
        {
            return await _context.Medicos.FindAsync(id);
        }
        public async Task<Medico> GuardarAsync(Medico medico)
        {
            await _context.Medicos.AddAsync(medico);
            await _context.SaveChangesAsync();
            return medico;
        }
    }
}
