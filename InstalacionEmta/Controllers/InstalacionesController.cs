using InstalacionEmta.Dtos;
using InstalacionEmta.Interfaces;
using InstalacionEmta.Services;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace InstalacionEmta.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class InstalacionesController : ControllerBase
    {
        private readonly IinstalacionesService _iInstalacionesService;
        public InstalacionesController(IinstalacionesService instalacionesService)
        {
            _iInstalacionesService = instalacionesService;
        }
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var lista = await _iInstalacionesService.GetAllAsync();
            return Ok(lista);
        }
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var instalaciones = await _iInstalacionesService.GetByIdAsync(id);
            if (instalaciones == null)
                return NotFound(new { mensaje = "Instalacion no encontrada" });
            return Ok(instalaciones);
        }
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] InstalacionesCreateDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            var creado = await _iInstalacionesService.AddAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = creado.Id },
           creado);
        }
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] InstalacionesUpdateDto
       dto)

        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            var actualizado = await _iInstalacionesService.UpdateAsync(id, dto);
            if (!actualizado)
                return BadRequest(new
                { mensaje = "No se pudo actualizar la instalacion" });
            return NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var eliminado = await _iInstalacionesService.DeleteAsync(id);
            if (!eliminado)
                return NotFound(new { mensaje = "Instalacion no encontrada" });
            return NoContent();
        }

        [HttpGet("buscador")]
        public async Task<IActionResult> GetAll([FromQuery] PostQueryFilter filter)
        {
            var response = await _iInstalacionesService.GetAllAsync(filter);
            return Ok(response);
        }

        [HttpGet("contador")]
        public async Task<IActionResult> Contador(DateTime desde, DateTime hasta)
        {
            var total = await _iInstalacionesService.ContarPorRangoAsync(desde, hasta);
            return Ok(total);
        }


    }
}
