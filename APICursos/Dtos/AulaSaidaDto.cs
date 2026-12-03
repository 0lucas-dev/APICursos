namespace APICursos.Dtos;

public class AulaSaidaDto
{
    public int Id { get; set; }

    public string Titulo { get; set; } = string.Empty;

    public int DuracaoMinutos { get; set; }

    public int CursoId { get; set; }

    public string CursoTitulo { get; set; } = string.Empty;
}
