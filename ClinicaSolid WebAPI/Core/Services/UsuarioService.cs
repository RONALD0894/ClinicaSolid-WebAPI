using ClinicaSolid_WebAPI.Core.Interfaces;
using ClinicaSolid_WebAPI.Core.Dtos;
using ClinicaSolid_WebAPI.Core.Models;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace ClinicaSolid_WebAPI.Core.Services
{
    public class UsuarioService:IUsuarioService
    {
        private readonly IUsuarioRepository _usuarioRepository;

        public UsuarioService(IUsuarioRepository usuarioRepository)
        {
            _usuarioRepository = usuarioRepository;
        }

        public async Task<CrearUsuarioDto> RegisterUserAsync(CrearUsuarioDto dto)
        {
            var existe=await _usuarioRepository.ObtenerPorEmailAsync(dto.Email);
            if (existe != null)
            {
                throw new Exception("El usuario ya existe");
            }
            var usuario = new Usuario
            {
                Nombre = dto.Nombre,
                Email = dto.Email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.PasswordHash)   
            };
            await _usuarioRepository.RegistrarAsync(usuario);

            return new CrearUsuarioDto
            {
                Nombre = usuario.Nombre,
                Email = usuario.Email
                // Evita devolver PasswordHash en la respuesta
            };
        }
        public async Task<LoginResponseDto> LoginUserAsync(LoginDto dto)
        {
            var usuario = await _usuarioRepository.ObtenerPorEmailAsync(dto.Email);

            if (usuario == null)
                throw new Exception("Usuario no encontrado");

            if (!BCrypt.Net.BCrypt.Verify(dto.Password, usuario.PasswordHash))
                throw new Exception("Contraseña incorrecta");

            string token = GenerarJwt(usuario);

            return new LoginResponseDto
            {
                Token = token
            };
        }
        public string GenerarJwt(Usuario usuario)
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.UTF8.GetBytes("Esta_es_una_llave_super_secreta_y_larga_de_al_menos_32_caracteres_!@#"); // Cambia esto por tu clave secreta
            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new Claim[]
                {
                    new Claim(ClaimTypes.Name, usuario.Nombre),
                    new Claim(ClaimTypes.Email, usuario.Email)
                }),
                Expires = DateTime.UtcNow.AddHours(1),

                Issuer = "ClinicaSolidWebAPI", // Cambia esto por tu emisor
                Audience = "ClinicaSolidWebAPI", // Cambia esto por tu audiencia
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
            };
            var token = tokenHandler.CreateToken(tokenDescriptor);
            return tokenHandler.WriteToken(token);
        }


    }
}
