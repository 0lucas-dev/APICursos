namespace APICursos.Dtos;

public class CursoSaidaDto
{
    public int Id { get; set; }

    public string Titulo { get; set; } = string.Empty;

    public string Categoria { get; set; } = string.Empty;

    public string Instrutor { get; set; } = string.Empty;

    public int AnoPublicacao { get; set; }

    public bool Concluido { get; set; }

    public double? Avaliacao { get; set; }

    public int CargaHoraria { get; set; }
}
