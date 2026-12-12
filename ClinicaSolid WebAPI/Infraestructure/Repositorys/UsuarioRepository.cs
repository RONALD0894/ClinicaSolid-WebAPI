using ClinicaSolid_WebAPI.Core.Interfaces;
using ClinicaSolid_WebAPI.Core.Models;
using ClinicaSolid_WebAPI.Infraestructure.Data;
using Microsoft.EntityFrameworkCore;

namespace ClinicaSolid_WebAPI.Infraestructure.Repositorys
{
    public class UsuarioRepository:IUsuarioRepository
    {
        private readonly  ApllicationDbContext _context;
        public UsuarioRepository(ApllicationDbContext context)
        {
            _context = context;
        }
        
        public async Task<Usuario> RegistrarAsync(Usuario usuario)
        {
            _context.Usuarios.Add(usuario);
            await _context.SaveChangesAsync();
            return usuario;
        }
        public async Task<Usuario?> ValidarUsuario(string email, string password)
        {
            var usuario = await _context.Usuarios.FirstOrDefaultAsync(u => u.Email == email);
            if (usuario == null || !BCrypt.Net.BCrypt.Verify(password, usuario.PasswordHash))
            {
                return null;
            }
            return usuario;
        }
        public async Task<Usuario?> ObtenerPorEmailAsync(string email)
        {
            return await _context.Usuarios.FirstOrDefaultAsync(u => u.Email == email);
        }
    }
}
