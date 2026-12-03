using APICursos.Dtos;

namespace APICursos.Services;

public interface ICursoService
{
    Task<List<CursoSaidaDto>> ListarAsync();
    Task<CursoSaidaDto?> ObterAsync(int id);
    Task<CursoSaidaDto> CriarAsync(CursoEntradaDto dto);
    Task<bool> AtualizarAsync(int id, CursoEntradaDto dto);
    Task<bool> RemoverAsync(int id);
}
