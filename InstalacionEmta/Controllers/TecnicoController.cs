using InstalacionEmta.Dtos;
using InstalacionEmta.Interfaces;
using InstalacionEmta.Models;
using InstalacionEmta.Services;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace InstalacionEmta.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TecnicoController : ControllerBase
    {
        private readonly ITecnicoService _tecnicosService;
        public TecnicoController(ITecnicoService tecnicoService)
        {
            _tecnicosService = tecnicoService;
        }
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var lista = await _tecnicosService.GetAllAsync();
            return Ok(lista);
        }
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var tecnico = await _tecnicosService.GetByIdAsync(id);
            if (tecnico == null)
                return NotFound(new { mensaje = "Tecnico no encontrado" });
            return Ok(tecnico);
        }
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] TecnicoCreateDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            var creado = await _tecnicosService.AddAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = creado.Id },
           creado);
        }
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] TecnicoUpdateDto
       dto)

        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            var actualizado = await _tecnicosService.UpdateAsync(id, dto);
            if (!actualizado)
                return BadRequest(new
                { mensaje = "No se pudo actualizar el tecnico" });
            return NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var eliminado = await _tecnicosService.DeleteAsync(id);
            if (!eliminado)
                return NotFound(new { mensaje = "Tecnico no encontrado" });
            return NoContent();
        }


        [HttpGet("buscador")]
        public async Task<IActionResult> GetAll([FromQuery] PostQueryFilter filter)
        {
            var response = await _tecnicosService.GetAllAsync(filter);
            return Ok(response);
        }

    }
}
