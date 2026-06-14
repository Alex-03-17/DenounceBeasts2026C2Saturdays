using System.ComponentModel.DataAnnotations;

namespace GestorEvaluaciones.Api.DTOs;

public class EvaluacionDto
{
    public int Id { get; set; }
    public string Titulo { get; set; } = string.Empty;
    public string Tipo { get; set; } = string.Empty;
    public decimal Ponderacion { get; set; }
    public DateTime FechaEntrega { get; set; }
    public int CursoId { get; set; }
    public string? CursoNombre { get; set; }
}

public class CreateEvaluacionDto
{
    [Required]
    [MaxLength(150)]
    public string Titulo { get; set; } = string.Empty;

    [Required]
    [MaxLength(50)]
    public string Tipo { get; set; } = string.Empty;

    [Range(0.01, 100, ErrorMessage = "La ponderacion debe estar entre 0.01 y 100.")]
    public decimal Ponderacion { get; set; }

    [Required]
    public DateTime FechaEntrega { get; set; }

    [Required]
    public int CursoId { get; set; }
}

public class UpdateEvaluacionDto
{
    [Required]
    [MaxLength(150)]
    public string Titulo { get; set; } = string.Empty;

    [Required]
    [MaxLength(50)]
    public string Tipo { get; set; } = string.Empty;

    [Range(0.01, 100, ErrorMessage = "La ponderacion debe estar entre 0.01 y 100.")]
    public decimal Ponderacion { get; set; }

    [Required]
    public DateTime FechaEntrega { get; set; }

    [Required]
    public int CursoId { get; set; }
}
