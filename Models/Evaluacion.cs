namespace GestorEvaluaciones.Api.Models;

public class Evaluacion
{
    public int Id { get; set; }

    public string Titulo { get; set; } = string.Empty;

    // Examen, Tarea, Proyecto
    public string Tipo { get; set; } = string.Empty;

    // Porcentaje sobre la nota final
    public decimal Ponderacion { get; set; }

    public DateTime FechaEntrega { get; set; }

    public int CursoId { get; set; }
    public Curso? Curso { get; set; }

    public ICollection<Calificacion> Calificaciones { get; set; } = new List<Calificacion>();
}
