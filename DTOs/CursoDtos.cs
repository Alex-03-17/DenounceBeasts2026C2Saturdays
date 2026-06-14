using System.ComponentModel.DataAnnotations;

namespace GestorEvaluaciones.Api.DTOs;

public class CursoDto
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Codigo { get; set; } = string.Empty;
    public int Creditos { get; set; }
}

public class CreateCursoDto
{
    [Required]
    [MaxLength(120)]
    public string Nombre { get; set; } = string.Empty;

    [Required]
    [MaxLength(20)]
    public string Codigo { get; set; } = string.Empty;

    [Range(1, 12)]
    public int Creditos { get; set; }
}

public class UpdateCursoDto
{
    [Required]
    [MaxLength(120)]
    public string Nombre { get; set; } = string.Empty;

    [Required]
    [MaxLength(20)]
    public string Codigo { get; set; } = string.Empty;

    [Range(1, 12)]
    public int Creditos { get; set; }
}
