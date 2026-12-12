using ClinicaSolid_WebAPI.Core.Dtos;

namespace ClinicaSolid_WebAPI.Core.Interfaces
{
    public interface IUsuarioService
    {
        Task<CrearUsuarioDto> RegisterUserAsync(CrearUsuarioDto dto);
        Task<LoginResponseDto> LoginUserAsync(LoginDto dto);
    }
}
