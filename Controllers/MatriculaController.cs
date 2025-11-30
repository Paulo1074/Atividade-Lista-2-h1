using Microsoft.AspNetCore.Mvc;
using ProjetoCursos.Services;
using ProjetoCursos.DTO;

namespace ProjetoCursos.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MatriculaController : ControllerBase
    {
        private readonly IMatriculaService _service;

        public MatriculaController(IMatriculaService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll() => Ok(await _service.GetAll());

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var m = await _service.GetById(id);
            return m == null ? NotFound() : Ok(m);
        }

        [HttpPost]
        public async Task<IActionResult> Create(MatriculaDTO dto)
        {
            var nova = await _service.Create(dto);
            return Ok(nova);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, MatriculaDTO dto)
        {
            var m = await _service.Update(id, dto);
            return m == null ? NotFound() : Ok(m);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var ok = await _service.Delete(id);
            return ok ? NoContent() : NotFound();
        }
    }
}