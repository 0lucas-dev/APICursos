using APICursos.Models;
using APICursos.Services;

namespace APICursos.Data;

public class CursoRepositoryMemoria : ICursoRepository
{
    private readonly List<Curso> _cursos =
    [
        new Curso { Id = 1, Titulo = "C# do Zero ao Avançado", Categoria = "Programação", Instrutor = "Ana Souza", AnoPublicacao = 2024, Concluido = true, CargaHoraria = 40 },
        new Curso { Id = 2, Titulo = "ASP.NET Core Web API", Categoria = "Programação", Instrutor = "Carlos Lima", AnoPublicacao = 2025, Concluido = false, CargaHoraria = 30 },
        new Curso { Id = 3, Titulo = "UX Design para Iniciantes", Categoria = "Design", Instrutor = "Mariana Alves", AnoPublicacao = 2023, Concluido = false, CargaHoraria = 20 }
    ];

    private int _proximoId = 4;

    public Task<List<Curso>> ListarAsync()
    {
        return Task.FromResult(_cursos.ToList());
    }

    public Task<Curso?> ObterAsync(int id)
    {
        return Task.FromResult<Curso?>(_cursos.FirstOrDefault(c => c.Id == id));
    }

    public Task<bool> ExisteAsync(string titulo, string instrutor, int? idIgnorado)
    {
        var existe = _cursos.Any(c =>
            c.Titulo == titulo &&
            c.Instrutor == instrutor &&
            (idIgnorado == null || c.Id != idIgnorado));

        return Task.FromResult(existe);
    }

    public void Adicionar(Curso curso)
    {
        curso.Id = _proximoId++;
        _cursos.Add(curso);
    }

    public void Remover(Curso curso)
    {
        _cursos.Remove(curso);
    }

    public Task SalvarAsync()
    {
        return Task.CompletedTask;
    }
}
