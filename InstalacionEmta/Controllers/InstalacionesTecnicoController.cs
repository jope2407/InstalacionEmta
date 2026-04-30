using InstalacionEmta.Dtos;
using InstalacionEmta.Interfaces;
using InstalacionEmta.Repositories;
using InstalacionEmta.Services;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace InstalacionEmta.Controllers
{

    [ApiController]
    [Route("api/[controller]")]
    public class InstalacionesTecnicoController : ControllerBase
    {
        private readonly IinstalacionTecnicoService _iInstalacionTecnicoService;
        public InstalacionesTecnicoController(IinstalacionTecnicoService instalacionTecnicoService)
        {
            _iInstalacionTecnicoService = instalacionTecnicoService;
        }
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var lista = await _iInstalacionTecnicoService.GetAllAsync();
            return Ok(lista);
        }
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var instalacionTecnico = await _iInstalacionTecnicoService.GetByIdAsync(id);
            if (instalacionTecnico == null)
                return NotFound(new { mensaje = "Instalacion Tecnica no encontrado" });
            return Ok(instalacionTecnico);
        }
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] InstalacionTecnicoCreateDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            var creado = await _iInstalacionTecnicoService.AddAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = creado.Id },
           creado);
        }
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] InstalacionTecnicoUpdateDto
       dto)

        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            var actualizado = await _iInstalacionTecnicoService.UpdateAsync(id, dto);
            if (!actualizado)
                return BadRequest(new
                { mensaje = "No se pudo actualizar la instalacion tecnica" });
            return NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var eliminado = await _iInstalacionTecnicoService.DeleteAsync(id);
            if (!eliminado)
                return NotFound(new { mensaje = "Instalacion tecnica no encontrada" });
            return NoContent();
        }

        [HttpGet("buscador")]
        public async Task<IActionResult> GetAll([FromQuery] PostQueryFilter filter)
        {
            var response = await _iInstalacionTecnicoService.GetAllAsync(filter);
            return Ok(response);
        }

    }
}
