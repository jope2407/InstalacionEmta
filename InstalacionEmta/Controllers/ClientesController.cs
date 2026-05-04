using InstalacionEmta.Dtos;
using InstalacionEmta.Interfaces;
using InstalacionEmta.Services;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace InstalacionEmta.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ClientesController : ControllerBase
    {
        private readonly IClienteService _clienteService;
        public ClientesController(IClienteService clienteService)
        {
            _clienteService = clienteService;
        }
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var lista = await _clienteService.GetAllAsync();
            return Ok(lista);
        }
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var cliente = await _clienteService.GetByIdAsync(id);
            if (cliente == null)
                return NotFound(new { mensaje = "Cliente no encontrado" });
            return Ok(cliente);
        }
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] ClienteCreateDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            var creado = await _clienteService.AddAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = creado.Id },
           creado);
        }
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] ClienteUpdateDto
       dto)

        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            var actualizado = await _clienteService.UpdateAsync(id, dto);
            if (!actualizado)
                return BadRequest(new
                { mensaje = "No se pudo actualizar el cliente" });
            return NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var eliminado = await _clienteService.DeleteAsync(id);
            if (!eliminado)
                return NotFound(new { mensaje = "Cliente no encontrado" });
            return NoContent();
        }

        [HttpGet("buscador")]
        public async Task<IActionResult> GetAll([FromQuery] PostQueryFilter filter)
        {
            var response = await _clienteService.GetAllAsync(filter);
            return Ok(response);
        }
    }
}
