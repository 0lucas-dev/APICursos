using APICursos.Dtos;
using APICursos.Models;

namespace APICursos.Services;

public class AulaService : IAulaService
{
    private readonly IAulaRepository _repositorio;
    private readonly ICursoRepository _cursoRepositorio;

    public AulaService(IAulaRepository repositorio, ICursoRepository cursoRepositorio)
    {
        _repositorio = repositorio;
        _cursoRepositorio = cursoRepositorio;
    }

    public async Task<List<AulaSaidaDto>> ListarAsync()
    {
        var aulas = await _repositorio.ListarAsync();
        return aulas.Select(ParaDto).ToList();
    }

    public async Task<List<AulaSaidaDto>?> ListarPorCursoAsync(int cursoId)
    {
        if (await _cursoRepositorio.ObterAsync(cursoId) is null)
        {
            return null;
        }

        var aulas = await _repositorio.ListarPorCursoAsync(cursoId);
        return aulas.Select(ParaDto).ToList();
    }

    public async Task<AulaSaidaDto?> ObterAsync(int id)
    {
        var aula = await _repositorio.ObterAsync(id);

        if (aula is null)
        {
            return null;
        }

        return ParaDto(aula);
    }

    public async Task<AulaSaidaDto> CriarAsync(AulaEntradaDto dto)
    {
        var curso = await ValidarRegrasAsync(dto, idIgnorado: null);

        var aula = new Aula
        {
            Titulo = dto.Titulo,
            DuracaoMinutos = dto.DuracaoMinutos,
            CursoId = curso.Id,
            Curso = curso
        };

        _repositorio.Adicionar(aula);
        await _repositorio.SalvarAsync();

        return ParaDto(aula);
    }

    public async Task<bool> AtualizarAsync(int id, AulaEntradaDto dto)
    {
        var aula = await _repositorio.ObterAsync(id);

        if (aula is null)
        {
            return false;
        }

        var curso = await ValidarRegrasAsync(dto, idIgnorado: id);

        aula.Titulo = dto.Titulo;
        aula.DuracaoMinutos = dto.DuracaoMinutos;
        aula.CursoId = curso.Id;
        aula.Curso = curso;

        await _repositorio.SalvarAsync();

        return true;
    }

    public async Task<bool> RemoverAsync(int id)
    {
        var aula = await _repositorio.ObterAsync(id);

        if (aula is null)
        {
            return false;
        }

        _repositorio.Remover(aula);
        await _repositorio.SalvarAsync();

        return true;
    }

    private async Task<Curso> ValidarRegrasAsync(AulaEntradaDto dto, int? idIgnorado)
    {
        var curso = await _cursoRepositorio.ObterAsync(dto.CursoId);

        if (curso is null)
        {
            throw new RegraDeNegocioException("O curso informado não existe.");
        }

        if (await _repositorio.ExisteAsync(dto.Titulo, dto.CursoId, idIgnorado))
        {
            throw new RegraDeNegocioException("Esse curso já tem uma aula com esse título.");
        }

        return curso;
    }

    private static AulaSaidaDto ParaDto(Aula aula)
    {
        return new AulaSaidaDto
        {
            Id = aula.Id,
            Titulo = aula.Titulo,
            DuracaoMinutos = aula.DuracaoMinutos,
            CursoId = aula.CursoId,
            CursoTitulo = aula.Curso?.Titulo ?? string.Empty
        };
    }
}
