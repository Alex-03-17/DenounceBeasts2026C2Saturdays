using System.ComponentModel.DataAnnotations;

namespace GestorEvaluaciones.Api.DTOs;

public class CalificacionDto
{
    public int Id { get; set; }
    public decimal Nota { get; set; }
    public DateTime FechaRegistro { get; set; }
    public int EstudianteId { get; set; }
    public string? EstudianteNombre { get; set; }
    public int EvaluacionId { get; set; }
    public string? EvaluacionTitulo { get; set; }
}

public class CreateCalificacionDto
{
    [Range(0, 100, ErrorMessage = "La nota debe estar entre 0 y 100.")]
    public decimal Nota { get; set; }

    [Required]
    public int EstudianteId { get; set; }

    [Required]
    public int EvaluacionId { get; set; }
}

public class UpdateCalificacionDto
{
    [Range(0, 100, ErrorMessage = "La nota debe estar entre 0 y 100.")]
    public decimal Nota { get; set; }

    [Required]
    public int EstudianteId { get; set; }

    [Required]
    public int EvaluacionId { get; set; }
}

public class PromedioEstudianteDto
{
    public int EstudianteId { get; set; }
    public string EstudianteNombre { get; set; } = string.Empty;
    public int CantidadCalificaciones { get; set; }
    public decimal Promedio { get; set; }
}
