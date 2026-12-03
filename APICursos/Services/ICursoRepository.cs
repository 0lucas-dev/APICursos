using APICursos.Models;

namespace APICursos.Services;

public interface ICursoRepository
{
    Task<List<Curso>> ListarAsync();
    Task<Curso?> ObterAsync(int id);
    Task<bool> ExisteAsync(string titulo, string instrutor, int? idIgnorado);
    void Adicionar(Curso curso);
    void Remover(Curso curso);
    Task SalvarAsync();
}
