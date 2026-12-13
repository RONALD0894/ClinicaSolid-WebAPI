using ClinicaSolid_WebAPI.Core.Dtos;
using ClinicaSolid_WebAPI.Core.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ClinicaSolid_WebAPI.Api
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    // SOLID - SRP: el controlador recibe solicitudes HTTP y responde; las reglas pertenecen a CitaService.
    // SOLID - DIP: recibe ICitaService por inyección y no conoce CitaService ni EF directamente.
    // SOLID - OCP: nuevas rutas o formatos pueden agregarse sin mover las responsabilidades existentes.
    public class CitasController(ICitaService citaService) : ControllerBase
    {
        // GET: api/citas lista todas las citas
        /// <summary>
        ///  Obtiene todas las citas
        /// </summary>
        /// <response code="200">Devuelve la lista de citas</response>
        /// <response code="400">Si ocurre un error al procesar la solicitud</response>
        [HttpGet]
        [ProducesResponseType(typeof(CitaResponseDto),StatusCodes.Status200OK)]
        [ProducesResponseType(400)] //Bad Request
        public async Task<ActionResult<IEnumerable<CitaResponseDto>>> GetAll()
        {
            var citas = await citaService.ObtenerTodasAsync();
            return Ok(citas);
        }
        /// <summary>
        ///  Obtiene una cita por su id
        /// </summary>
        /// <response code="200"> Devuelve la cita solicitada</response>
        /// <response code="404"> Si no se encuentra la cita con el id proporcionado</response>
        // GET: api/citas/{id} obtiene una cita por su id
        [HttpGet("{id:int}")]
        [ProducesResponseType(200)]
        [ProducesResponseType(400)]
        public async Task<ActionResult<CitaResponseDto>> GetById(int id)
        {
            var cita = await citaService.ObtenerPorIdAsync(id);
            return cita is null ? NotFound() : Ok(cita);
        }
        ///<summary>
        ///  Crea una nueva cita
        ///  </summary>
        ///  <response code="201"> Devuelve la cita creada</response>
        ///  <response code="400"> Si ocurre un error al procesar la solicitud</response>
        // POST: api/citas crea una nueva cita
        [HttpPost]
        [ProducesResponseType(200)]
        [ProducesResponseType(400)]
        public async Task<ActionResult<CitaResponseDto>> Create([FromBody] CrearCitaDto dto)
        {
            try
            {
                var creada = await citaService.GuardarAsync(dto);
                return CreatedAtAction(nameof(GetById), new { id = creada.Id }, creada);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }
        // PUT: api/citas/{id} actualiza una cita existente
        /// <summary>
        /// Actualiza una cita existente.   
        /// </summary>
        /// <response code="200"> Devuelve la cita actualizada</response>
        /// <response code="404"> Si no se encuentra la cita con el id proporcionado</response>
        [HttpPut("{id:int}")]
        [ProducesResponseType(200)]
        [ProducesResponseType(400)]
        public async Task<IActionResult> Update(int id, [FromBody] ActualizarCitaDto dto)
        {
            var actualizada = await citaService.ActualizarAsync(id,dto);
            return  actualizada is null ? NotFound() : Ok(actualizada);
        }
        //Cancelar una cita
        /// <summary>
        /// Cancela una cita existente.
        /// </summary>
        /// <response code="200"> La cita fue cancelada exitosamente</response>
        /// <response code="404"> Si no se encuentra la cita con el id proporcionado</response>
        [HttpPatch("{id:int}/cancelar")]
        [ProducesResponseType(200)]
        [ProducesResponseType(400)]
        public async Task<IActionResult> Cancel(int id)
        {
            var cancelada = await citaService.CancelarAsync(id);
            return cancelada ? NoContent() : NotFound();
        }
        //Eliminar una cita
        /// <summary>
        /// Elimina una cita existente.
        /// </summary>
        /// <response code="200"> La cita fue eliminada exitosamente</response>
        /// <response code="404"> Si no se encuentra la cita con el id proporcionado</response>
        [HttpDelete("{id:int}")]
        [ProducesResponseType(200)]
        [ProducesResponseType(400)]
        public async Task<IActionResult> Delete(int id)
        {
            var eliminada = await citaService.EliminarAsync(id);
            return eliminada ? NoContent() : NotFound();
        }
    }
}