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
        [HttpGet]
        public async Task<ActionResult<IEnumerable<CitaResponseDto>>> GetAll()
        {
            var citas = await citaService.ObtenerTodasAsync();
            return Ok(citas);
        }
        // GET: api/citas/{id} obtiene una cita por su id
        [HttpGet("{id:int}")]
        public async Task<ActionResult<CitaResponseDto>> GetById(int id)
        {
            var cita = await citaService.ObtenerPorIdAsync(id);
            return cita is null ? NotFound() : Ok(cita);
        }
        // POST: api/citas crea una nueva cita
        [HttpPost]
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
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] ActualizarCitaDto dto)
        {
            var actualizada = await citaService.ActualizarAsync(id,dto);
            return  actualizada is null ? NotFound() : Ok(actualizada);
        }
        //Cancelar una cita
        [HttpPatch("{id:int}/cancelar")]
        public async Task<IActionResult> Cancel(int id)
        {
            var cancelada = await citaService.CancelarAsync(id);
            return cancelada ? NoContent() : NotFound();
        }
        //Eliminar una cita
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var eliminada = await citaService.EliminarAsync(id);
            return eliminada ? NoContent() : NotFound();
        }
    }
}