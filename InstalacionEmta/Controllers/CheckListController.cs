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
    public class CheckListController : ControllerBase
    {
        private readonly ICheckListService _checkLisService;
        public CheckListController(ICheckListService checkListService)
        {
            _checkLisService = checkListService;
        }
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var lista = await _checkLisService.GetAllAsync();
            return Ok(lista);
        }
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var checkList = await _checkLisService.GetByIdAsync(id);
            if (checkList == null)
                return NotFound(new { mensaje = "CheckList no encontrado" });
            return Ok(checkList);
        }
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CheckListCreateDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            var creado = await _checkLisService.AddAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = creado.Id },
           creado);
        }
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] CheckListUpdateDto
       dto)

        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            var actualizado = await _checkLisService.UpdateAsync(id, dto);
            if (!actualizado)
                return BadRequest(new
                { mensaje = "No se pudo actualizar el CheckList" });
            return NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var eliminado = await _checkLisService.DeleteAsync(id);
            if (!eliminado)
                return NotFound(new { mensaje = "CheckList no encontrado" });
            return NoContent();
        }


        [HttpGet("buscador")]
        public async Task<IActionResult> GetAll([FromQuery] PostQueryFilter filter)
        {
            var response = await _checkLisService.GetAllAsync(filter);
            return Ok(response);
        }
    }
}
