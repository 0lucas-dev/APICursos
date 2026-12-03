using APICursos.Dtos;

namespace APICursos.Services;

public interface IAulaService
{
    Task<List<AulaSaidaDto>> ListarAsync();
    Task<List<AulaSaidaDto>?> ListarPorCursoAsync(int cursoId);
    Task<AulaSaidaDto?> ObterAsync(int id);
    Task<AulaSaidaDto> CriarAsync(AulaEntradaDto dto);
    Task<bool> AtualizarAsync(int id, AulaEntradaDto dto);
    Task<bool> RemoverAsync(int id);
}
