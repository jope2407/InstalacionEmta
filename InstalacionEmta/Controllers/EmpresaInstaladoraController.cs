using InstalacionEmta.Dtos;
using InstalacionEmta.Interfaces;
using InstalacionEmta.Services;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace InstalacionEmta.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EmpresaInstaladoraController : ControllerBase
    {
        private readonly IEmpresaInstaladoraService _empresaInstaladoraService;
        public EmpresaInstaladoraController(IEmpresaInstaladoraService empresaInstaladoraService)
        {
            _empresaInstaladoraService = empresaInstaladoraService;
        }
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var lista = await _empresaInstaladoraService.GetAllAsync();
            return Ok(lista);
        }
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var empresaInstaladora = await _empresaInstaladoraService.GetByIdAsync(id);
            if (empresaInstaladora == null)
                return NotFound(new { mensaje = "Empresa Instaladora no encontrado" });
            return Ok(empresaInstaladora);
        }
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] EmpresaInstaladoraCreateDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            var creado = await _empresaInstaladoraService.AddAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = creado.Id },
           creado);
        }
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] EmpresaInstaladoraUpdateDto
       dto)

        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            var actualizado = await _empresaInstaladoraService.UpdateAsync(id, dto);
            if (!actualizado)
                return BadRequest(new
                { mensaje = "No se pudo actualizar la empresa instaladora" });
            return NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var eliminado = await _empresaInstaladoraService.DeleteAsync(id);
            if (!eliminado)
                return NotFound(new { mensaje = "Empresa instaladora no encontrado" });
            return NoContent();
        }

        [HttpGet("buscador")]
        public async Task<IActionResult> GetAll([FromQuery] PostQueryFilter filter)
        {
            var response = await _empresaInstaladoraService.GetAllAsync(filter);
            return Ok(response);
        }
    }
}
