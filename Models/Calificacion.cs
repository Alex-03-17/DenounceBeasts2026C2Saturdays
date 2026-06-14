namespace GestorEvaluaciones.Api.Models;

public class Calificacion
{
    public int Id { get; set; }

    // Escala 0 a 100
    public decimal Nota { get; set; }

    public DateTime FechaRegistro { get; set; }

    public int EstudianteId { get; set; }
    public Estudiante? Estudiante { get; set; }

    public int EvaluacionId { get; set; }
    public Evaluacion? Evaluacion { get; set; }
}
