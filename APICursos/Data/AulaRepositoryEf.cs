using APICursos.Models;
using APICursos.Services;
using Microsoft.EntityFrameworkCore;

namespace APICursos.Data;

public class AulaRepositoryEf : IAulaRepository
{
    private readonly AppDbContext _context;

    public AulaRepositoryEf(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<Aula>> ListarAsync()
    {
        return await _context.Aulas
            .Include(a => a.Curso)
            .ToListAsync();
    }

    public async Task<List<Aula>> ListarPorCursoAsync(int cursoId)
    {
        return await _context.Aulas
            .Include(a => a.Curso)
            .Where(a => a.CursoId == cursoId)
            .ToListAsync();
    }

    public async Task<Aula?> ObterAsync(int id)
    {
        return await _context.Aulas
            .Include(a => a.Curso)
            .FirstOrDefaultAsync(a => a.Id == id);
    }

    public async Task<bool> ExisteAsync(string titulo, int cursoId, int? idIgnorado)
    {
        return await _context.Aulas.AnyAsync(a =>
            a.Titulo == titulo &&
            a.CursoId == cursoId &&
            (idIgnorado == null || a.Id != idIgnorado));
    }

    public void Adicionar(Aula aula)
    {
        _context.Aulas.Add(aula);
    }

    public void Remover(Aula aula)
    {
        _context.Aulas.Remove(aula);
    }

    public async Task SalvarAsync()
    {
        await _context.SaveChangesAsync();
    }
}
