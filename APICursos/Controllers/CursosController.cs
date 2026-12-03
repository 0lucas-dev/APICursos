using APICursos.Dtos;
using APICursos.Services;
using Microsoft.AspNetCore.Mvc;

namespace APICursos.Controllers;

[Route("api/[controller]")]
[ApiController]
public class CursosController : ControllerBase
{
    private readonly ICursoService _servico;

    public CursosController(ICursoService servico)
    {
        _servico = servico;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<CursoSaidaDto>>> GetCursos()
    {
        return Ok(await _servico.ListarAsync());
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<CursoSaidaDto>> GetCurso(int id)
    {
        var curso = await _servico.ObterAsync(id);

        if (curso is null)
        {
            return NotFound();
        }

        return Ok(curso);
    }

    [HttpPost]
    public async Task<ActionResult<CursoSaidaDto>> PostCurso(CursoEntradaDto dto)
    {
        try
        {
            var criado = await _servico.CriarAsync(dto);
            return CreatedAtAction(nameof(GetCurso), new { id = criado.Id }, criado);
        }
        catch (RegraDeNegocioException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> PutCurso(int id, CursoEntradaDto dto)
    {
        try
        {
            var atualizado = await _servico.AtualizarAsync(id, dto);

            if (!atualizado)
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
    public async Task<IActionResult> DeleteCurso(int id)
    {
        var removido = await _servico.RemoverAsync(id);

        if (!removido)
        {
            return NotFound();
        }

        return NoContent();
    }
}
