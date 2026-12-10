using ClinicaSolid_WebAPI.Core.Interfaces;
using Microsoft.EntityFrameworkCore;
using ClinicaSolid_WebAPI.Core.Models;
using ClinicaSolid_WebAPI.Infraestructure.Data;

namespace ClinicaSolid_WebAPI.Infraestructure.Repositorys
{
    // SOLID - SRP: esta clase se ocupa exclusivamente de persistir y consultar entidades Cita con EF Core.
    // SOLID - DIP/LSP: implementa ICitaRepository y puede sustituirse sin afectar a CitaService si conserva el contrato.
    // SOLID - OCP: cambiar de proveedor podría hacerse con otra implementación de ICitaRepository,
    // en lugar de modificar CitaService.
    public class CitaRepository :ICitaRepository
    {
        private readonly ApllicationDbContext _context;
        
        public CitaRepository(ApllicationDbContext context)
        {
            _context = context;
        }
        public async Task<IEnumerable<Cita>> ObtenerTodasAsync()
        {
            return await _context.Citas.ToListAsync();
        }
        public async Task<Cita?> ObtenerPorIdAsync(int id)
        {
            return await _context.Citas.FindAsync(id);
        }
        public async Task<Cita> GuardarAsync(Cita cita)
        {
            await _context.Citas.AddAsync(cita);
            await _context.SaveChangesAsync();
            return cita;
        }
        public async Task<Cita> ActualizarAsync(Cita cita)
        {
            _context.Citas.Update(cita);
            await _context.SaveChangesAsync();
            return cita;
        }
        public async Task<bool> CancelarAsync(int id)
        {
            var cita = await _context.Citas.FindAsync(id);
            if (cita == null)
            {
                return false;
            }
            cita.Estado = "Cancelada";
            _context.Citas.Update(cita);
            await _context.SaveChangesAsync();
            return true;
        }
        public async Task<bool> EliminarAsync(int id)
        {
            var cita = await _context.Citas.FindAsync(id);
            if (cita == null)
            {
                return false;
            }
            _context.Citas.Remove(cita);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
