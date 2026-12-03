using System.ComponentModel.DataAnnotations;

namespace APICursos.Dtos;

public class CursoEntradaDto
{
    [Required(ErrorMessage = "O título é obrigatório.")]
    public string Titulo { get; set; } = string.Empty;

    public string Categoria { get; set; } = string.Empty;

    public string Instrutor { get; set; } = string.Empty;

    [Range(2000, 2100, ErrorMessage = "Ano de publicação inválido.")]
    public int AnoPublicacao { get; set; }

    public bool Concluido { get; set; }

    [Range(0, 10, ErrorMessage = "A avaliação deve estar entre 0 e 10.")]
    public double? Avaliacao { get; set; }

    [Range(1, 500, ErrorMessage = "A carga horária deve estar entre 1 e 500 horas.")]
    public int CargaHoraria { get; set; }
}
