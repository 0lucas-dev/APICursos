using System.ComponentModel.DataAnnotations;

namespace APICursos.Dtos;

public class AulaEntradaDto
{
    [Required(ErrorMessage = "O título é obrigatório.")]
    public string Titulo { get; set; } = string.Empty;

    [Range(1, 600, ErrorMessage = "A duração deve estar entre 1 e 600 minutos.")]
    public int DuracaoMinutos { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Informe o curso da aula.")]
    public int CursoId { get; set; }
}
