using Microsoft.AspNetCore.Mvc;
using GestionDeCursosApi.Models;
using GestionDeCursosApi.Services;

namespace GestionDeCursosApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CursosController : ControllerBase
    {
        private readonly CursoService _cursoService;

        public CursosController(CursoService cursoService)
        {
            _cursoService = cursoService;
        }

        [HttpGet]
        public IActionResult GetCursos()
        {
            return Ok(_cursoService.GetAll());
        }

        [HttpGet("{id}")]
        public IActionResult GetCursoById(int id)
        {
            var curso = _cursoService.GetById(id);

            if (curso == null)
            {
                return NotFound();
            }

            return Ok(curso);
        }

        [HttpPost]
        public IActionResult PostCurso([FromBody] CursoData nuevoCurso)
        {
            var cursoCreado = _cursoService.Add(nuevoCurso);
            return Created("", cursoCreado);
        }

        [HttpPut("{id}")]
        public IActionResult PutCurso(int id, [FromBody] CursoData cursoActualizado)
        {
            var curso = _cursoService.Update(id, cursoActualizado);

            if (curso == null)
            {
                return NotFound();
            }

            return Ok(curso);
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteCurso(int id)
        {
            var curso = _cursoService.Delete(id);

            if (curso == null)
            {
                return NotFound();
            }

            return NoContent();
        }
    }
}