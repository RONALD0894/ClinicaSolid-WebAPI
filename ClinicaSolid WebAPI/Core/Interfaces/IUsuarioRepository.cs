using ClinicaSolid_WebAPI.Core.Models;

namespace ClinicaSolid_WebAPI.Core.Interfaces
{
    public interface IUsuarioRepository
    {
        Task<Usuario> RegistrarAsync(Usuario usuario);
        Task<Usuario?> ValidarUsuario(string email, string password);
        Task<Usuario?> ObtenerPorEmailAsync(string email);
        

    }
}
