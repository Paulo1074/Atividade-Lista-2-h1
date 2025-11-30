using Microsoft.AspNetCore.Mvc;
using ProjetoCursos.Services;
using ProjetoCursos.DTO;

namespace ProjetoCursos.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CursoController : ControllerBase
    {
        private readonly ICursoService _service;

        public CursoController(ICursoService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll() => Ok(await _service.GetAll());

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var c = await _service.GetById(id);
            return c == null ? NotFound() : Ok(c);
        }

        [HttpPost]
        public async Task<IActionResult> Create(CursoDTO dto)
        {
            var novo = await _service.Create(dto);
            return Ok(novo);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, CursoDTO dto)
        {
            var c = await _service.Update(id, dto);
            return c == null ? NotFound() : Ok(c);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var ok = await _service.Delete(id);
            return ok ? NoContent() : NotFound();
        }
    }
}