using APICursos.Models;

namespace APICursos.Services;

public interface IAulaRepository
{
    Task<List<Aula>> ListarAsync();
    Task<List<Aula>> ListarPorCursoAsync(int cursoId);
    Task<Aula?> ObterAsync(int id);
    Task<bool> ExisteAsync(string titulo, int cursoId, int? idIgnorado);
    void Adicionar(Aula aula);
    void Remover(Aula aula);
    Task SalvarAsync();
}
