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
        /// <summary>
        ///  Registrar un nuevo usuario
        /// </summary>
        /// <response code="200"> Devuelve el usuario registrado</response>
        /// <response code="400"> Si ocurre un error al procesar la solicitud</response>
        [HttpPost("register")]
        [ProducesResponseType(200)]
        [ProducesResponseType(400)]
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
        /// <summary>
        ///  Login de usuario
        /// </summary>
        /// <response code="200"> Devuelve el token de autenticación</response>
        /// <response code="400"> Si ocurre un error al procesar la solicitud</response>
        [HttpPost("login")]
        [ProducesResponseType(200)]
        [ProducesResponseType(400)]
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
