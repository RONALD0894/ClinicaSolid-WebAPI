using ClinicaSolid_WebAPI.Core.Dtos;
using Microsoft.AspNetCore.Mvc;
using ClinicaSolid_WebAPI.Core.Interfaces;
    

namespace ClinicaSolid_WebAPI.Api
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController:ControllerBase
    {
        private readonly IUsuarioService _usuarioService;

        public AuthController(IUsuarioService usuarioService)
        {
            _usuarioService = usuarioService;
        }

        //1.-Registro de usuario
        [HttpPost("register")]
        public async Task<IActionResult> RegisterUserAsync([FromBody] CrearUsuarioDto usuarioDto)
        {
            var user = await _usuarioService.RegisterUserAsync(usuarioDto);
            if (user == null)
            {
                return BadRequest("Error al registrar el usuario.");
            }

            return Ok(user);
        }
        //2.-Login de usuario
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto dto)
        {
            var resultado = await _usuarioService.LoginUserAsync(dto);
            if (resultado == null)
            {
                return Unauthorized("Credenciales inválidas.");
            }

            return Ok(resultado);
        }
    }
}
