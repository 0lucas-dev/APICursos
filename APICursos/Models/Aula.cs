using System.ComponentModel.DataAnnotations;

namespace APICursos.Models;

public class Aula
{
    public int Id { get; set; }

    [Required(ErrorMessage = "O título é obrigatório.")]
    public string Titulo { get; set; } = string.Empty;

    [Range(1, 600, ErrorMessage = "A duração deve estar entre 1 e 600 minutos.")]
    public int DuracaoMinutos { get; set; }

    public int CursoId { get; set; }

    public virtual Curso? Curso { get; set; }
}
