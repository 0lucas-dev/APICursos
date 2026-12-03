using APICursos.Dtos;
using APICursos.Models;

namespace APICursos.Services;

public class CursoService : ICursoService
{
    private readonly ICursoRepository _repositorio;

    public CursoService(ICursoRepository repositorio)
    {
        _repositorio = repositorio;
    }

    public async Task<List<CursoSaidaDto>> ListarAsync()
    {
        var cursos = await _repositorio.ListarAsync();
        return cursos.Select(ParaDto).ToList();
    }

    public async Task<CursoSaidaDto?> ObterAsync(int id)
    {
        var curso = await _repositorio.ObterAsync(id);

        if (curso is null)
        {
            return null;
        }

        return ParaDto(curso);
    }

    public async Task<CursoSaidaDto> CriarAsync(CursoEntradaDto dto)
    {
        await ValidarRegrasAsync(dto, idIgnorado: null);

        var curso = new Curso
        {
            Titulo = dto.Titulo,
            Categoria = dto.Categoria,
            Instrutor = dto.Instrutor,
            AnoPublicacao = dto.AnoPublicacao,
            Concluido = dto.Concluido,
            Avaliacao = dto.Avaliacao,
            CargaHoraria = dto.CargaHoraria
        };

        _repositorio.Adicionar(curso);
        await _repositorio.SalvarAsync();

        return ParaDto(curso);
    }

    public async Task<bool> AtualizarAsync(int id, CursoEntradaDto dto)
    {
        var curso = await _repositorio.ObterAsync(id);

        if (curso is null)
        {
            return false;
        }

        await ValidarRegrasAsync(dto, idIgnorado: id);

        curso.Titulo = dto.Titulo;
        curso.Categoria = dto.Categoria;
        curso.Instrutor = dto.Instrutor;
        curso.AnoPublicacao = dto.AnoPublicacao;
        curso.Concluido = dto.Concluido;
        curso.Avaliacao = dto.Avaliacao;
        curso.CargaHoraria = dto.CargaHoraria;

        await _repositorio.SalvarAsync();

        return true;
    }

    public async Task<bool> RemoverAsync(int id)
    {
        var curso = await _repositorio.ObterAsync(id);

        if (curso is null)
        {
            return false;
        }

        _repositorio.Remover(curso);
        await _repositorio.SalvarAsync();

        return true;
    }

    private async Task ValidarRegrasAsync(CursoEntradaDto dto, int? idIgnorado)
    {
        if (await _repositorio.ExisteAsync(dto.Titulo, dto.Instrutor, idIgnorado))
        {
            throw new RegraDeNegocioException("Já existe um curso com esse título para esse instrutor.");
        }

        if (dto.AnoPublicacao > DateTime.Now.Year)
        {
            throw new RegraDeNegocioException("O ano de publicação não pode estar no futuro.");
        }

        if (dto.Avaliacao is not null && !dto.Concluido)
        {
            throw new RegraDeNegocioException("Só é possível avaliar um curso concluído.");
        }
    }

    private static CursoSaidaDto ParaDto(Curso curso)
    {
        return new CursoSaidaDto
        {
            Id = curso.Id,
            Titulo = curso.Titulo,
            Categoria = curso.Categoria,
            Instrutor = curso.Instrutor,
            AnoPublicacao = curso.AnoPublicacao,
            Concluido = curso.Concluido,
            Avaliacao = curso.Avaliacao,
            CargaHoraria = curso.CargaHoraria
        };
    }
}
