using APICursos.Models;
using APICursos.Services;
using Microsoft.EntityFrameworkCore;

namespace APICursos.Data;

public class CursoRepositoryEf : ICursoRepository
{
    private readonly AppDbContext _context;

    public CursoRepositoryEf(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<Curso>> ListarAsync()
    {
        return await _context.Cursos.ToListAsync();
    }

    public async Task<Curso?> ObterAsync(int id)
    {
        return await _context.Cursos.FindAsync(id);
    }

    public async Task<bool> ExisteAsync(string titulo, string instrutor, int? idIgnorado)
    {
        return await _context.Cursos.AnyAsync(c =>
            c.Titulo == titulo &&
            c.Instrutor == instrutor &&
            (idIgnorado == null || c.Id != idIgnorado));
    }

    public void Adicionar(Curso curso)
    {
        _context.Cursos.Add(curso);
    }

    public void Remover(Curso curso)
    {
        _context.Cursos.Remove(curso);
    }

    public async Task SalvarAsync()
    {
        await _context.SaveChangesAsync();
    }
}
