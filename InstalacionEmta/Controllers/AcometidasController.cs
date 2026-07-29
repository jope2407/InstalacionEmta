using InstalacionEmta.Dtos;
using InstalacionEmta.Interfaces;
using InstalacionEmta.Services;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace InstalacionEmta.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AcometidasController : ControllerBase
    {
        private readonly IAcometidaService _acometidaService;
        public AcometidasController(IAcometidaService acometidaService)
        {
            _acometidaService = acometidaService;
        }
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var lista = await _acometidaService.GetAllAsync();
            return Ok(lista);
        }
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var acometida = await _acometidaService.GetByIdAsync(id);
            if (acometida == null)
                return NotFound(new { mensaje = "Acometida no encontrado" });
            return Ok(acometida);
        }
        [HttpPost]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> Create([FromForm] AcometidasCreateDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            var creado = await _acometidaService.AddAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = creado.Id },
           creado);
        }
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] AcometidasUpdateDto dto)
    
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            var actualizado = await _acometidaService.UpdateAsync(id, dto);
            if (!actualizado)
                return BadRequest(new
                { mensaje = "No se pudo actualizar la Acometida " });
            return NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var eliminado = await _acometidaService.DeleteAsync(id);
            if (!eliminado)
                return NotFound(new { mensaje = "Acometida no encontrado" });
            return NoContent();
        }

        [HttpGet("buscador")]
        public async Task<IActionResult> GetAll([FromQuery] PostQueryFilter filter)
        {
            var response = await _acometidaService.GetAllAsync(filter);
            return Ok(response);
        }
    }
}
