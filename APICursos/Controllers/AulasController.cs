using APICursos.Dtos;
using APICursos.Services;
using Microsoft.AspNetCore.Mvc;

namespace APICursos.Controllers;

[Route("api/[controller]")]
[ApiController]
public class AulasController : ControllerBase
{
    private readonly IAulaService _servico;

    public AulasController(IAulaService servico)
    {
        _servico = servico;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<AulaSaidaDto>>> GetAulas()
    {
        return Ok(await _servico.ListarAsync());
    }

    [HttpGet("/api/Cursos/{cursoId}/aulas")]
    public async Task<ActionResult<IEnumerable<AulaSaidaDto>>> GetAulasDoCurso(int cursoId)
    {
        var aulas = await _servico.ListarPorCursoAsync(cursoId);

        if (aulas is null)
        {
            return NotFound();
        }

        return Ok(aulas);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<AulaSaidaDto>> GetAula(int id)
    {
        var aula = await _servico.ObterAsync(id);

        if (aula is null)
        {
            return NotFound();
        }

        return Ok(aula);
    }

    [HttpPost]
    public async Task<ActionResult<AulaSaidaDto>> PostAula(AulaEntradaDto dto)
    {
        try
        {
            var criada = await _servico.CriarAsync(dto);
            return CreatedAtAction(nameof(GetAula), new { id = criada.Id }, criada);
        }
        catch (RegraDeNegocioException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> PutAula(int id, AulaEntradaDto dto)
    {
        try
        {
            var atualizada = await _servico.AtualizarAsync(id, dto);

            if (!atualizada)
            {
                return NotFound();
            }

            return NoContent();
        }
        catch (RegraDeNegocioException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteAula(int id)
    {
        var removida = await _servico.RemoverAsync(id);

        if (!removida)
        {
            return NotFound();
        }

        return NoContent();
    }
}
